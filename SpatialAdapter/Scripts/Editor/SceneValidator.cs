using UnityEditor.Build.Reporting;
using UnityEditor.Build;
using UnityEngine.SceneManagement;
using UnityEngine;

namespace ByteDance.PICO.SpatialAdapter.Editor {
    public class SceneValidator : IProcessSceneWithReport
    {
        public int callbackOrder => -1;

        public void OnProcessScene(Scene scene, BuildReport report)
        {
            // Keep warning when a scene has no SpatialCamera, but allow multiple cameras so
            // additive scene loading can promote another SpatialCamera to Current at runtime.
            SpatialCamera[] spatialCameras = Object.FindObjectsOfType<SpatialCamera>();
            if (spatialCameras.Length == 0)
            {
                Debug.LogWarning($"SpatialAdapter: Spatial Camera missing in scene {scene.name}!");
            }
        }
    }
}
