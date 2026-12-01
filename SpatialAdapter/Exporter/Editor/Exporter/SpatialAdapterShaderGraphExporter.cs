using System.IO;
using UnityEditor;
using ByteDance.PICO.SpatialAdapter.Exporter.Editor.ShaderGraph;
using UnityEngine;

namespace ByteDance.PICO.SpatialAdapter.Exporter.Editor
{
    internal class SpatialAdapterShaderGraphExporter : SpatialAdapterAssetExporter<int>
    {
        public SpatialAdapterShaderGraphExporter(SpatialAdapterExporterSettings inSettings) : base(inSettings)
        {
        }
        
        public override bool RegisterAsset(string assetPath, string exportedPath, bool isAssetDirty)
        {
            if (!AssetExportManager.ExportShaderGraphs)
            {
                return true;
            }

            Shader shader;
            
            var asset = AssetDatabase.LoadMainAssetAtPath(assetPath);
            if (asset is Shader)
            {
                shader = asset as Shader;
            }
            else
            {
                Debug.LogWarning($"SpatialAdapter ShaderGraph Exporter: Invalid shader at {assetPath}");
                return true;
            }

            if (SharedShaderGraphExporter.Enabled)
            {
                SharedShaderGraphExporter.RegisterGraph(assetPath, isAssetDirty);
                AddExportedPath(shader.GetInstanceID(), exportedPath);
                return true;
            }

            if (!isAssetDirty)
            {
                AddExportedPath(shader.GetInstanceID(), exportedPath);
                return true;
            }

            if (!ShaderGraphExporter.ExportShaderGraph(
                    assetPath,
                    exportedPath,
                    AssetExportHelpers.GetExportDirectory(),
                    out string failureMessage))
            {
                DeleteStaleExport(exportedPath);
                Debug.LogWarning(failureMessage);
                return true;
            }


            AddExportedPath(shader.GetInstanceID(), exportedPath);
            return true;
        }

        private static void DeleteStaleExport(string exportedPath)
        {
            DeleteIfExists(exportedPath);

            var exportedFilename = Path.GetFileNameWithoutExtension(exportedPath);
            var sourceExtension = Path.GetExtension(exportedFilename);
            if (sourceExtension == ".shadergraph" || sourceExtension == ".shadersubgraph")
            {
                string plainUsdaPath = Path.Combine(
                    Path.GetDirectoryName(exportedPath) ?? string.Empty,
                    Path.GetFileNameWithoutExtension(exportedFilename) + Path.GetExtension(exportedPath));
                DeleteIfExists(plainUsdaPath);
            }
        }

        private static void DeleteIfExists(string path)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}
