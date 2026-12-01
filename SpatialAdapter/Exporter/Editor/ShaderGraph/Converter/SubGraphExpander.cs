using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Graphing;
using UnityEditor.ShaderGraph;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

namespace ByteDance.PICO.SpatialAdapter.Exporter.Editor.ShaderGraph
{
    internal sealed class SubGraphExpander
    {
        private const int MaxNestingDepth = 64;
        private readonly Dictionary<string, string> sourceGraphs = new();
        private readonly HashSet<string> activePaths = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<AbstractMaterialNode, string> nodeOrigins = new();

        [Serializable]
        private sealed class InputSlotMap
        {
            public List<string> m_PropertyGuids = new();
            public List<int> m_PropertyIds = new();
        }

        // Only graphs deserialized for export are modified. Cached source text is never mutated.
        internal void Expand(GraphData graph, string assetPath)
        {
            ExpandGraph(graph, assetPath, assetPath);
        }

        internal string DescribeNode(AbstractMaterialNode node)
        {
            return nodeOrigins.TryGetValue(node, out var origin) ? $"{node.name} ({origin})" : node.name;
        }

        private void ExpandGraph(GraphData graph, string assetPath, string context)
        {
            if (!activePaths.Add(assetPath))
                throw new InvalidOperationException($"Circular subgraph dependency: {context}.");
            try
            {
                if (activePaths.Count > MaxNestingDepth)
                    throw new InvalidOperationException($"Subgraph nesting exceeds {MaxNestingDepth}: {context}.");

                foreach (var node in graph.GetNodes<SubGraphNode>().ToArray())
                    ExpandSubgraph(graph, node, context);
            }
            finally
            {
                activePaths.Remove(assetPath);
            }
        }

        private void ExpandSubgraph(GraphData parent, SubGraphNode instance, string context)
        {
            string path = AssetDatabase.GUIDToAssetPath(instance.subGraphGuid);
            string childContext = $"{context} -> {instance.name} [{instance.objectId}] -> {path}";
            if (string.IsNullOrEmpty(path) || !File.Exists(path) ||
                !string.Equals(Path.GetExtension(path), ".shadersubgraph", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    $"Missing or invalid subgraph '{instance.subGraphGuid}' referenced by {context} -> {instance.name} [{instance.objectId}].");
            }
            if (activePaths.Contains(path))
                throw new InvalidOperationException($"Circular subgraph dependency: {childContext}.");

            try
            {
                if (!sourceGraphs.TryGetValue(path, out var source))
                {
                    source = File.ReadAllText(path, Encoding.UTF8);
                    sourceGraphs.Add(path, source);
                }
                GraphData child = ShaderGraphDeserializer.LoadGraphData(path, source);
                ExpandGraph(child, path, childContext);

                var outputs = child.GetNodes<SubGraphOutputNode>().ToArray();
                if (outputs.Length != 1)
                    throw new InvalidOperationException("A subgraph must contain exactly one output node.");
                var outputNode = outputs[0];

                var inputBindings = ComputeInputBindings(parent, child, instance);
                var (outputBindings, outputDestinations) = ComputeOutputBindings(parent, instance, outputNode, inputBindings);
                ComputeEdges(parent, child, instance, outputNode, inputBindings,
                    outputBindings, outputDestinations, childContext);
            }
            catch (Exception e)
            {
                throw new InvalidOperationException($"Unable to expand subgraph {childContext}: {e.Message}", e);
            }
        }

        private static Dictionary<PropertyNode, SlotReference> ComputeInputBindings(
            GraphData parent, GraphData child, SubGraphNode instance)
        {
            // Slot IDs are persistent mappings, not property order, display names, or GUID hashes.
            var inputMap = JsonUtility.FromJson<InputSlotMap>(JsonUtility.ToJson(instance));
            if (inputMap == null || inputMap.m_PropertyGuids == null || inputMap.m_PropertyIds == null ||
                inputMap.m_PropertyGuids.Count != inputMap.m_PropertyIds.Count)
                throw new InvalidOperationException("Invalid subgraph input slot mapping.");

            var inputBindings = new Dictionary<PropertyNode, SlotReference>();
            var propertyBindings = new Dictionary<AbstractShaderProperty, SlotReference>();
            foreach (var propertyNode in child.GetNodes<PropertyNode>())
            {
                var property = propertyNode.property;
                if (property == null)
                    throw new InvalidOperationException("Subgraph property node has no property.");
                if (!propertyBindings.TryGetValue(property, out var binding))
                {
                    int index = inputMap.m_PropertyGuids.IndexOf(property.guid.ToString());
                    if (index < 0)
                        throw new InvalidOperationException($"No caller input mapping for property '{property.displayName}'. Promoted subgraph properties are not supported.");
                    var input = instance.FindInputSlot<MaterialSlot>(inputMap.m_PropertyIds[index]);
                    if (input == null)
                        throw new InvalidOperationException($"Missing caller input for property '{property.displayName}'.");
                    binding = BindInput(parent, instance, property, input);
                    propertyBindings.Add(property, binding);
                }
                inputBindings.Add(propertyNode, binding);
            }
            return inputBindings;
        }

        private static (Dictionary<int, SlotReference> bindings, Dictionary<int, SlotReference> destinations)
            ComputeOutputBindings(GraphData parent, SubGraphNode instance, SubGraphOutputNode outputNode,
                Dictionary<PropertyNode, SlotReference> inputBindings)
        {
            var outputBindings = new Dictionary<int, SlotReference>();
            var outputDestinations = new Dictionary<int, SlotReference>();
            foreach (var output in instance.GetOutputSlots<MaterialSlot>())
            {
                var input = outputNode.FindInputSlot<MaterialSlot>(output.id);
                if (input == null || input.concreteValueType != output.concreteValueType)
                    throw new InvalidOperationException($"Missing or incompatible output mapping for '{output.RawDisplayName()}' (slot {output.id}).");
                if (IsResource(input))
                {
                    var sourceSlot = ShaderGraphUtil.SlotUtil.GetOutputSlot(input);
                    var binding = sourceSlot == null
                        ? CreateResource(parent, instance, input, $"Output_{output.id}")
                        : sourceSlot.owner is PropertyNode propertyNode
                            ? inputBindings[propertyNode]
                            : sourceSlot.slotReference;
                    outputBindings.Add(output.id, binding);
                    continue;
                }
                if (TypeUtil.GetMaterialXDataType(input) == MaterialXDataType.Unsupported ||
                    input.concreteValueType == ConcreteSlotValueType.Gradient ||
                    input.concreteValueType == ConcreteSlotValueType.Cubemap ||
                    input.concreteValueType == ConcreteSlotValueType.Texture3D)
                    throw new InvalidOperationException($"Unsupported subgraph output '{output.RawDisplayName()}' of type {input.concreteValueType}.");
                var port = CreatePort(parent, instance, input, $"Output_{output.id}");
                outputBindings.Add(output.id, port.Output.slotReference);
                outputDestinations.Add(output.id, port.Input.slotReference);
            }
            if (outputBindings.Count == 0)
                throw new InvalidOperationException("Subgraph has no outputs.");
            return (outputBindings, outputDestinations);
        }

        private void ComputeEdges(GraphData parent, GraphData child, SubGraphNode instance,
            SubGraphOutputNode outputNode, Dictionary<PropertyNode, SlotReference> inputBindings,
            Dictionary<int, SlotReference> outputBindings, Dictionary<int, SlotReference> outputDestinations,
            string childContext)
        {
            // Capture edges before moving nodes: changing IDs invalidates the child's lookup tables.
            var childEdges = child.edges.ToArray();
            foreach (var node in child.GetNodes<AbstractMaterialNode>())
            {
                if (node is PropertyNode || node is SubGraphOutputNode)
                    continue;
                node.OverrideObjectId(instance.objectId, node.objectId);
                node.group = null;
                nodeOrigins.TryAdd(node, childContext);
                parent.AddNode(node);
            }
            foreach (var edge in childEdges)
            {
                var sourceSlot = edge.outputSlot;
                if (sourceSlot.node is PropertyNode propertyNode)
                    sourceSlot = inputBindings[propertyNode];
                var targetSlot = edge.inputSlot;
                if (targetSlot.node == outputNode)
                {
                    if (!outputBindings.ContainsKey(targetSlot.slotId))
                        throw new InvalidOperationException($"No caller output mapping for slot {targetSlot.slotId}.");
                    if (!outputDestinations.TryGetValue(targetSlot.slotId, out targetSlot))
                        continue;
                }
                Connect(parent, sourceSlot, targetSlot);
            }

            var instanceEdges = instance.GetSlots<MaterialSlot>()
                .SelectMany(slot => parent.GetEdges(slot.slotReference)).Distinct().ToArray();
            var downstreamEdges = instanceEdges.Where(edge => edge.outputSlot.node == instance).ToArray();
            foreach (var edge in instanceEdges)
                parent.RemoveEdge(edge);
            parent.RemoveNode(instance);
            foreach (var edge in downstreamEdges)
            {
                if (!outputBindings.TryGetValue(edge.outputSlot.slotId, out var sourceSlot))
                    throw new InvalidOperationException($"No source for output slot {edge.outputSlot.slotId}.");
                Connect(parent, sourceSlot, edge.inputSlot);
            }
        }

        private static SlotReference BindInput(GraphData parent, SubGraphNode instance,
            AbstractShaderProperty property, MaterialSlot input)
        {
            var upstream = ShaderGraphUtil.SlotUtil.GetOutputSlot(input);
            switch (input.concreteValueType)
            {
                case ConcreteSlotValueType.Texture2D:
                case ConcreteSlotValueType.SamplerState:
                    // Resource converters inspect their source nodes for texture paths and sampler settings.
                    if (upstream != null)
                        return upstream.slotReference;
                    return CreateResource(parent, instance, input, $"Input_{property.objectId}");
                case ConcreteSlotValueType.Boolean:
                case ConcreteSlotValueType.Vector1:
                case ConcreteSlotValueType.Vector2:
                case ConcreteSlotValueType.Vector3:
                case ConcreteSlotValueType.Vector4:
                case ConcreteSlotValueType.Matrix2:
                case ConcreteSlotValueType.Matrix3:
                case ConcreteSlotValueType.Matrix4:
                    var port = CreatePort(parent, instance, input, $"Input_{property.objectId}");
                    if (property is ColorShaderProperty)
                        port.PortType = MaterialXDataType.Color4;
                    if (upstream != null)
                        Connect(parent, upstream.slotReference, port.Input.slotReference);
                    return port.Output.slotReference;
                default:
                    throw new InvalidOperationException(
                        $"Unsupported subgraph input '{property.displayName}' of type {input.concreteValueType}.");
            }
        }

        private static bool IsResource(MaterialSlot slot)
        {
            return slot.concreteValueType == ConcreteSlotValueType.Texture2D ||
                slot.concreteValueType == ConcreteSlotValueType.SamplerState;
        }

        private static SlotReference CreateResource(GraphData parent, SubGraphNode instance,
            MaterialSlot slot, string identity)
        {
            AbstractMaterialNode resource;
            if (slot is Texture2DInputMaterialSlot texture)
            {
                resource = new Texture2DAssetNode { texture = texture.texture };
            }
            else if (slot is SamplerStateMaterialSlot sampler)
            {
                var state = sampler.defaultSamplerState ?? new TextureSamplerState();
                resource = new SamplerStateNode { filter = state.filter, wrap = state.wrap };
            }
            else
            {
                throw new InvalidOperationException($"Unsupported resource port '{slot.RawDisplayName()}'.");
            }
            resource.OverrideObjectId(instance.objectId, identity);
            parent.AddNode(resource);
            return resource.GetOutputSlots<MaterialSlot>().Single().slotReference;
        }

        private static SubGraphPortNode CreatePort(GraphData parent, SubGraphNode instance,
            MaterialSlot slot, string identity)
        {
            var port = new SubGraphPortNode();
            port.Initialize(slot);
            port.OverrideObjectId(instance.objectId, identity);
            parent.AddNode(port);
            return port;
        }

        private static void Connect(GraphData graph, SlotReference source, SlotReference destination)
        {
            if (graph.Connect(source, destination) == null)
                throw new InvalidOperationException(
                    $"Cannot connect '{source.node?.name}.{source.slotId}' to '{destination.node?.name}.{destination.slotId}'.");
        }
    }

    [Serializable]
    internal sealed class SubGraphPortNode : AbstractMaterialNode
    {
        internal MaterialSlot Input => FindInputSlot<MaterialSlot>(0);
        internal MaterialSlot Output => FindOutputSlot<MaterialSlot>(1);
        [SerializeField] internal MaterialXDataType PortType;

        public SubGraphPortNode()
        {
            name = "Subgraph Port";
        }

        internal void Initialize(MaterialSlot source)
        {
            PortType = TypeUtil.GetMaterialXDataType(source);
            var type = source.concreteValueType.ToSlotValueType();
            var input = MaterialSlot.CreateMaterialSlot(type, 0, "In", "In", SlotType.Input, Vector4.zero);
            input.CopyValuesFrom(source);
            AddSlot(input);
            AddSlot(MaterialSlot.CreateMaterialSlot(type, 1, "Out", "Out", SlotType.Output, Vector4.zero));
        }
    }

    internal sealed class SubGraphPortNodeConverter : NodeConverterBase<SubGraphPortNode>
    {
        public override void Convert(AbstractMaterialNode shaderGraphNode, MaterialXGraphData graph, StagingEdges edges)
        {
            var port = (SubGraphPortNode)shaderGraphNode;
            string name = ShaderGraphUtil.NodeUtil.GetNodeName(port);
            var node = graph.AddNode(name,
                port.Input.isConnected ? MaterialXNodeType.Dot : MaterialXNodeType.Constant, port.PortType);
            if (port.Input.isConnected)
            {
                node.AddPort("in", port.PortType);
                edges.AddShaderGraphEdgeAndPort(port.Input, name, "in");
                edges.PassthroughNodes.Add(name);
            }
            else
            {
                var value = ShaderGraphUtil.SlotUtil.GetSlotDefaultValue(port.Input);
                if (value == null)
                    throw new InvalidOperationException($"No default value for subgraph port '{name}'.");
                node.AddPortWithValue("value", port.PortType, value);
            }
            edges.AddPort(port.Output.slotReference, name);
        }
    }
}
