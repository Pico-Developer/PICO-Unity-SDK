using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace ByteDance.PICO.SpatialAdapter.Exporter.Editor.ShaderGraph
{
    // Owners preserve descriptors referenced by GLBs skipped during incremental exports.
    public static class SharedShaderGraphExporter
    {
        public const string ManifestFilename = "ShaderGraphMaterials.json";
        public const string PlaceholderPrefix = "SHADERGRAPH_V2.";
        private const string ModeFilename = "ShaderGraphExportMode.txt";
        private const string TextureDirectory = "ShaderGraphTextures";

        [Serializable]
        private class Manifest
        {
            public int version = 1;
            public List<Graph> graphs = new();
            public List<MaterialRecord> materials = new();
        }

        [Serializable]
        private class Graph
        {
            public string guid;
            public string path;
            public string materialPath;
            public string hash;
        }

        [Serializable]
        private class MaterialRecord
        {
            public string id;
            public string graph;
            public string graphHash;
            public List<Input> inputs = new();
            public List<string> owners = new();
        }

        [Serializable]
        private class Input
        {
            public string name;
            public string type;
            public float[] values = Array.Empty<float>();
            public string texture = "";
            public string sourceTexture = "";
            public bool linear;
        }

        private static string root;
        private static string owner;
        private static Manifest manifest;
        private static readonly Dictionary<string, MaterialXGraphData> preparedGraphs = new();
        private static readonly HashSet<string> activeOwners = new();
        private static readonly HashSet<string> rebuiltOwners = new();
        private static readonly HashSet<string> activeGraphs = new();
        private static readonly HashSet<string> copiedTextures = new();

        public static bool Enabled { get; private set; }
        public static int Revision { get; private set; }
        public static readonly List<string> ResourcePaths = new();

        public static void Initialize(string exportRoot, bool enabled)
        {
            root = exportRoot;
            Enabled = enabled;
            Revision = 0;
            owner = null;
            preparedGraphs.Clear();
            activeOwners.Clear();
            rebuiltOwners.Clear();
            activeGraphs.Clear();
            copiedTextures.Clear();
            ResourcePaths.Clear();
            manifest = new Manifest();

            string modePath = Path.Combine(root, ModeFilename);
            string previousMode = File.Exists(modePath) ? File.ReadAllText(modePath) : "legacy";
            string mode = enabled ? "shared-v1" : "disabled-v1";
            bool reset = previousMode != mode;
            if (enabled && !reset)
            {
                try
                {
                    manifest = JsonUtility.FromJson<Manifest>(File.ReadAllText(Path.Combine(root, ManifestFilename)));
                    reset = manifest == null || manifest.version != 1 || manifest.graphs == null || manifest.materials == null;
                    if (!reset)
                        reset = manifest.graphs.Any(g => g == null || !SafePath(g.path) || !SafePath(g.materialPath))
                            || manifest.materials.Any(m => m == null || m.owners == null || m.inputs == null ||
                                string.IsNullOrEmpty(m.id) || !SafePath(m.graph) ||
                                m.inputs.Any(i => i == null || i.texture == null ||
                                    (!string.IsNullOrEmpty(i.sourceTexture) && !SafePath(i.sourceTexture)) ||
                                    (i.texture.Length > 0 && (!SafePath(i.texture) || !i.texture.StartsWith(TextureDirectory + "/", StringComparison.Ordinal)))));
                }
                catch (Exception)
                {
                    reset = true;
                }
            }

            // Only the exporter-owned Temp directory is invalidated on a format change.
            if (reset)
            {
                if (Directory.Exists(root))
                    Directory.Delete(root, true);
                manifest = new Manifest();
            }
            Directory.CreateDirectory(root);
            if (enabled)
                RefreshResourcePaths();
        }

        public static IDisposable BeginAsset(string assetPath, bool dirty)
        {
            return new AssetScope(assetPath, dirty);
        }

        private sealed class AssetScope : IDisposable
        {
            private readonly string previousOwner;
            public AssetScope(string assetPath, bool dirty)
            {
                previousOwner = owner;
                owner = assetPath.Replace('\\', '/');
                if (!Enabled)
                    return;
                activeOwners.Add(owner);
                if (dirty)
                    RebuildOwner();
            }
            public void Dispose() => owner = previousOwner;
        }

        private static void RebuildOwner()
        {
            if (!rebuiltOwners.Add(owner))
                return;
            foreach (var record in manifest.materials)
                record.owners.Remove(owner);
            ++Revision;
        }

        public static void RegisterGraph(string assetPath, bool dirty)
        {
            assetPath = assetPath.Replace('\\', '/');
            activeGraphs.Add(assetPath);
            var existing = manifest.graphs.Find(g => g.path == assetPath);
            string hash = AssetDatabase.GetAssetDependencyHash(assetPath).ToString();
            string output = Path.Combine(root, assetPath + ".usda");
            if (!dirty && existing != null && existing.hash == hash && File.Exists(output))
                return;

            var graph = PrepareGraph(assetPath);
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            File.WriteAllText(output, MaterialXGraphSerializer.Serialize(graph));
            ShaderGraphExporter.ExportTextures(graph, root);
            if (existing != null)
                manifest.graphs.Remove(existing);
            manifest.graphs.Add(new Graph
            {
                guid = AssetDatabase.AssetPathToGUID(assetPath),
                path = assetPath,
                hash = hash,
                materialPath = assetPath + "/MaterialX/Materials/" +
                    graph.Nodes.Single(n => n.NodeType == MaterialXNodeType.Material).Name
            });
            ++Revision;
        }

        private static MaterialXGraphData PrepareGraph(string assetPath)
        {
            if (preparedGraphs.TryGetValue(assetPath, out var graph))
                return graph;
            if (!ShaderGraphExporter.TryLoadGraph(assetPath, null, out graph, out var error))
                throw new InvalidOperationException(error);
            preparedGraphs.Add(assetPath, graph);
            return graph;
        }

        public static string RegisterMaterial(Material material)
        {
            if (!Enabled)
                return owner == null ? null : string.Empty;
            if (string.IsNullOrEmpty(owner))
                throw new InvalidOperationException("Shared ShaderGraph materials require an active asset export.");
            RebuildOwner();
            string assetPath = AssetDatabase.GetAssetPath(material.shader).Replace('\\', '/');
            RegisterGraph(assetPath, false);
            var graph = PrepareGraph(assetPath);
            var graphRecord = manifest.graphs.Single(g => g.path == assetPath);
            var record = new MaterialRecord { graph = graphRecord.materialPath, graphHash = graphRecord.hash };
            foreach (var name in graph.InputNodeNames.OrderBy(n => n, StringComparer.Ordinal))
            {
                if (!material.HasProperty(name))
                    continue;
                var node = graph.GetNode(name);
                var input = new Input { name = name, type = node.DataType.ToTypeString() };
                if (node.DataType == MaterialXDataType.Filename)
                {
                    var texture = material.GetTexture(name);
                    if (texture == null)
                        continue; // Match legacy null-texture inheritance.
                    input.texture = ExportTexture(texture);
                    input.sourceTexture = AssetDatabase.GetAssetPath(texture);
                    // Match the existing USDA serializer's srgb_texture input metadata.
                    input.linear = false;
                }
                else
                {
                    switch (node.DataType)
                    {
                        case MaterialXDataType.Boolean:
                            input.values = new[] { material.GetFloat(name) != 0 ? 1f : 0f };
                            break;
                        case MaterialXDataType.Float:
                        case MaterialXDataType.Integer:
                        case MaterialXDataType.Vector2:
                        case MaterialXDataType.Vector3:
                        case MaterialXDataType.Vector4:
                        case MaterialXDataType.Color3:
                        case MaterialXDataType.Color4:
                            input.values = USDBuilder.GetOverrideInputPort(graph, node, material, false).Value;
                            break;
                        default:
                            throw new InvalidOperationException(
                                $"ShaderGraph: {material.name}.{name} has unsupported type {input.type}.");
                    }
                    if (input.values == null || input.values.Any(v => float.IsNaN(v) || float.IsInfinity(v)))
                        throw new InvalidOperationException($"Shared ShaderGraph: invalid value for {material.name}.{name}.");
                    if (input.values.SequenceEqual(node.GetPort("value").Value ?? Array.Empty<float>()))
                        continue;
                }
                record.inputs.Add(input);
            }

            string identity = AssetDatabase.TryGetGUIDAndLocalFileIdentifier(material, out string guid, out long localId)
                ? guid + ":" + localId
                : owner + ":" + material.name;
            // Content-addressed IDs make stale manifests fail instead of applying old values.
            record.id = Hash(identity + "\n" + JsonUtility.ToJson(record));
            var existing = manifest.materials.Find(m => m.id == record.id);
            if (existing == null)
            {
                manifest.materials.Add(record);
                existing = record;
            }
            if (!existing.owners.Contains(owner))
                existing.owners.Add(owner);
            ++Revision;
            RefreshResourcePaths();
            return PlaceholderPrefix + record.id;
        }

        private static string ExportTexture(Texture texture)
        {
            string source = AssetDatabase.GetAssetPath(texture);
            string extension = Path.GetExtension(source).ToLowerInvariant();
            if (!(texture is Texture2D) || !File.Exists(source) ||
                !new[] { ".png", ".jpg", ".jpeg", ".ktx", ".ktx1", ".ktx2" }.Contains(extension))
                throw new InvalidOperationException(
                    $"ShaderGraph texture '{texture.name}' must be a PNG, JPEG or KTX Texture2D asset.");

            string path = TextureOutputPath(source);
            if (copiedTextures.Add(path))
            {
                Directory.CreateDirectory(Path.Combine(root, TextureDirectory));
                File.Copy(source, Path.Combine(root, path), true);
            }
            return path;
        }

        public static bool HasMissingResources(string assetPath)
        {
            return Enabled && manifest.materials.Where(m => m.owners.Contains(assetPath.Replace('\\', '/')))
                .Any(m => !manifest.graphs.Any(g => g.materialPath == m.graph && g.hash == m.graphHash
                        && (string.IsNullOrEmpty(g.guid) || AssetDatabase.GUIDToAssetPath(g.guid) == g.path))
                    || m.inputs.Any(i => i.texture.Length > 0 && (!File.Exists(Path.Combine(root, i.texture))
                        || (!string.IsNullOrEmpty(i.sourceTexture) && i.texture != TextureOutputPath(i.sourceTexture)))));
        }

        private static string TextureOutputPath(string source) => TextureDirectory + "/" +
            AssetDatabase.AssetPathToGUID(source) + "-" + AssetDatabase.GetAssetDependencyHash(source) +
            Path.GetExtension(source).ToLowerInvariant();

        public static void UpdateShaderGraphMaterialManifest()
        {
            if (Enabled)
            {
                foreach (var record in manifest.materials)
                    record.owners.RemoveAll(o => !activeOwners.Contains(o));
                manifest.materials.RemoveAll(m => m.owners.Count == 0);
                foreach (var graph in manifest.graphs.ToArray())
                {
                    if (activeGraphs.Contains(graph.path) || manifest.materials.Any(m => m.graph == graph.materialPath))
                        continue;
                    File.Delete(Path.Combine(root, graph.path + ".usda"));
                    manifest.graphs.Remove(graph);
                }
                manifest.graphs = manifest.graphs.OrderBy(g => g.path, StringComparer.Ordinal).ToList();
                manifest.materials = manifest.materials.OrderBy(m => m.id, StringComparer.Ordinal).ToList();
                foreach (var record in manifest.materials)
                    record.owners.Sort(StringComparer.Ordinal);
                RefreshResourcePaths();
                string textureRoot = Path.Combine(root, TextureDirectory);
                if (Directory.Exists(textureRoot))
                {
                    foreach (var path in Directory.GetFiles(textureRoot))
                        if (!ResourcePaths.Contains(RelativeResource(TextureDirectory + "/" + Path.GetFileName(path))))
                            File.Delete(path);
                }
                foreach (var path in ResourcePaths.Where(p => !p.EndsWith(ManifestFilename, StringComparison.Ordinal)))
                    if (!File.Exists(Path.Combine(Path.GetDirectoryName(root), path)))
                        throw new IOException($"Missing shared ShaderGraph resource: {path}");

                string output = Path.Combine(root, ManifestFilename);
                string json = JsonUtility.ToJson(manifest, true);
                if (Encoding.UTF8.GetByteCount(json) > 16 * 1024 * 1024)
                    throw new InvalidOperationException("Shared ShaderGraph manifest exceeds the backend's 16 MB limit.");
                File.WriteAllText(output + ".tmp", json, new UTF8Encoding(false));
                if (File.Exists(output))
                    File.Delete(output);
                File.Move(output + ".tmp", output);
            }
        }

        public static void MarkBuildSuccessful()
        {
            File.WriteAllText(Path.Combine(root, ModeFilename), Enabled ? "shared-v1" : "disabled-v1");
        }

        public static void EndExport()
        {
            Enabled = false;
            preparedGraphs.Clear();
            owner = null;
        }

        private static void RefreshResourcePaths()
        {
            ResourcePaths.Clear();
            ResourcePaths.Add(RelativeResource(ManifestFilename));
            ResourcePaths.AddRange(manifest.materials.SelectMany(m => m.inputs)
                .Where(i => !string.IsNullOrEmpty(i.texture)).Select(i => RelativeResource(i.texture))
                .Distinct().OrderBy(p => p, StringComparer.Ordinal));
        }

        private static string RelativeResource(string path) => Path.GetFileName(root) + "/" + path;

        private static bool SafePath(string path) => !string.IsNullOrEmpty(path) && !Path.IsPathRooted(path)
            && path.IndexOfAny(new[] { '\\', ':', '\0' }) < 0
            && path.Split('/').All(part => part.Length > 0 && part != "." && part != "..");

        private static string Hash(string value)
        {
            using var hash = SHA256.Create();
            return BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(value))).Replace("-", "").ToLowerInvariant();
        }
    }
}
