using System.Collections.Generic;
using UnityEditor.ShaderGraph;

namespace ByteDance.PICO.SpatialAdapter.Exporter.Editor.ShaderGraph
{
    internal class SplitNodeConverter : NodeConverterBase<SplitNode>
    {
        private static bool TryHandleScalarInput(
            AbstractMaterialNode shaderGraphNode,
            MaterialSlot inputSlot,
            IReadOnlyList<MaterialSlot> outputSlots,
            MaterialXGraphData graph,
            StagingEdges stagingEdges)
        {
            if (inputSlot.isConnected &&
                TryGetUpstreamPort(inputSlot, graph, stagingEdges, out var srcPort, out var upstreamInputType) &&
                upstreamInputType == MaterialXDataType.Float)
            {
                foreach (var outputSlot in outputSlots)
                {
                    if (outputSlot.isConnected)
                        stagingEdges.AddPort(outputSlot.slotReference, srcPort.xNode, srcPort.xPort);
                }

                return true;
            }

            if (TypeUtil.GetMaterialXDataType(inputSlot) != MaterialXDataType.Float)
                return false;

            string scalarNodeName = ShaderGraphUtil.NodeUtil.GetNodeName(shaderGraphNode, "SplitScalar");
            if (graph.GetOrAddNode(scalarNodeName, MaterialXNodeType.Constant, MaterialXDataType.Float, out var scalarNode))
            {
                var defaultNumericValue = ShaderGraphUtil.SlotUtil.GetSlotDefaultValue(inputSlot);
                if (defaultNumericValue != null)
                    scalarNode.AddPortWithValue("value", MaterialXDataType.Float, defaultNumericValue);
                else
                    scalarNode.AddPortWithValue("value", MaterialXDataType.Float, 0.0f);
            }

            foreach (var outputSlot in outputSlots)
            {
                if (outputSlot.isConnected)
                    stagingEdges.AddPort(outputSlot.slotReference, scalarNodeName);
            }

            return true;
        }

        private static MaterialXDataType InferUnconnectedInputType(
            MaterialSlot inputSlot,
            IReadOnlyList<MaterialSlot> outputSlots)
        {
            MaterialXDataType inputType = TypeUtil.GetMaterialXDataType(inputSlot);
            if (inputSlot is not DynamicVectorMaterialSlot)
                return inputType;

            int maxChannelIndex = 0;
            foreach (var outputSlot in outputSlots)
            {
                if (!outputSlot.isConnected)
                    continue;

                string channel = GetChannel(outputSlot);
                if (string.IsNullOrEmpty(channel))
                    continue;

                maxChannelIndex = System.Math.Max(maxChannelIndex, channel[0] switch
                {
                    'r' or 'x' => 1,
                    'g' or 'y' => 2,
                    'b' or 'z' => 3,
                    'a' or 'w' => 4,
                    _ => 0
                });
            }

            return maxChannelIndex switch
            {
                4 => MaterialXDataType.Vector4,
                3 => MaterialXDataType.Vector3,
                2 => MaterialXDataType.Vector2,
                _ => inputType
            };
        }

        private static bool TryGetUpstreamPort(
            MaterialSlot slot,
            MaterialXGraphData graph,
            StagingEdges stagingEdges,
            out (string xNode, string xPort) srcPort,
            out MaterialXDataType inputType)
        {
            srcPort = default;
            inputType = default;
            if (!slot.isConnected)
                return false;

            var upstreamSlot = ShaderGraphUtil.SlotUtil.GetOutputSlot(slot);
            if (upstreamSlot == null)
                return false;

            inputType = TypeUtil.GetMaterialXDataType(upstreamSlot);

            if (!stagingEdges.SlotToPort.TryGetValue(upstreamSlot.slotReference, out srcPort))
            {
                ConverterLookup.ConvertNode(upstreamSlot.owner, graph, stagingEdges);
                if (!stagingEdges.SlotToPort.TryGetValue(upstreamSlot.slotReference, out srcPort))
                    return false;
            }

            return true;
        }

        private static string GetChannel(MaterialSlot outputSlot)
        {
            return outputSlot.RawDisplayName() switch
            {
                "R" => "r",
                "G" => "g",
                "B" => "b",
                "A" => "a",
                "X" => "x",
                "Y" => "y",
                "Z" => "z",
                "W" => "w",
                _ => outputSlot.shaderOutputName?.ToUpperInvariant() switch
                {
                    "R" => "r",
                    "G" => "g",
                    "B" => "b",
                    "A" => "a",
                    "X" => "x",
                    "Y" => "y",
                    "Z" => "z",
                    "W" => "w",
                    _ => null
                }
            };
        }

        public override void Convert(AbstractMaterialNode shaderGraphNode, MaterialXGraphData graph, StagingEdges stagingEdges)
        {
            var inputSlot = ShaderGraphUtil.SlotUtil.GetPrimaryInputSlot(shaderGraphNode);
            if (inputSlot == null)
                return;

            var outputSlots = new List<MaterialSlot>();
            shaderGraphNode.GetOutputSlots(outputSlots);
            if (TryHandleScalarInput(shaderGraphNode, inputSlot, outputSlots, graph, stagingEdges))
                return;

            MaterialXDataType inputType = InferUnconnectedInputType(inputSlot, outputSlots);

            foreach (var outputSlot in outputSlots)
            {
                if (!outputSlot.isConnected)
                    continue;

                string channel = GetChannel(outputSlot);
                if (string.IsNullOrEmpty(channel))
                    continue;

                string separateNodeName = ShaderGraphUtil.NodeUtil.GetNodeName(shaderGraphNode, $"Separate_{outputSlot.RawDisplayName()}");
                if (!graph.GetOrAddNode(separateNodeName, MaterialXNodeType.Swizzle, MaterialXDataType.Float, out var separateNode))
                {
                    stagingEdges.AddPort(outputSlot.slotReference, separateNode.Name);
                    continue;
                }

                separateNode.AddPortWithStringValue("channels", MaterialXDataType.String, channel);
                var defaultNumericValue = ShaderGraphUtil.SlotUtil.GetSlotDefaultValue(inputSlot);
                var defaultStringValue = ShaderGraphUtil.SlotUtil.GetSlotDefaultFilename(inputSlot);

                if (TryGetUpstreamPort(inputSlot, graph, stagingEdges, out var srcPort, out var upstreamInputType))
                {
                    separateNode.AddPort("in", upstreamInputType);
                    graph.AddEdge(srcPort.xNode, separateNode.Name, "in");
                }
                else if (defaultNumericValue != null)
                {
                    separateNode.AddPortWithValue("in", inputType, defaultNumericValue);
                }
                else if (!string.IsNullOrEmpty(defaultStringValue))
                {
                    separateNode.AddPortWithStringValue("in", inputType, defaultStringValue);
                }
                else
                {
                    separateNode.AddPort("in", inputType);
                }

                stagingEdges.AddPort(outputSlot.slotReference, separateNode.Name);
            }
        }
    }
}
