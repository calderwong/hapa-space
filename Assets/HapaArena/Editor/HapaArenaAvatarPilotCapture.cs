using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Hapa.Arena.Editor
{
    public static class HapaArenaAvatarPilotCapture
    {
        public static void Capture()
        {
            var outputDirectory = Environment.GetEnvironmentVariable("HAPA_ARENA_CAPTURE_DIR");
            if (string.IsNullOrWhiteSpace(outputDirectory))
                throw new InvalidOperationException("HAPA_ARENA_CAPTURE_DIR is required.");
            Directory.CreateDirectory(outputDirectory);
            CapturePrefab(HapaArenaAvatarPilotBuilder.PrefabPath, Path.Combine(outputDirectory, "unity-red-pilot.png"));
            CapturePrefab(HapaArenaAvatarPilotBuilder.FallbackPrefabPath, Path.Combine(outputDirectory, "unity-red-pilot-fallback.png"));
            Debug.Log($"[Hapa Arena] Captured Red pilot presentations at {outputDirectory}.");
        }

        private static void CapturePrefab(string prefabPath, string outputPath)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null) throw new FileNotFoundException("Pilot prefab is missing.", prefabPath);
            var instance = UnityEngine.Object.Instantiate(prefab);
            instance.transform.position = Vector3.zero;
            instance.SetActive(true);
            var cameraObject = new GameObject("PilotCaptureCamera");
            var lightObject = new GameObject("PilotCaptureLight");
            var texture = new RenderTexture(768, 768, 24, RenderTextureFormat.ARGB32);
            var readable = new Texture2D(768, 768, TextureFormat.RGBA32, false);
            try
            {
                var renderers = instance.GetComponentsInChildren<Renderer>(true);
                var bounds = renderers.Length > 0 ? renderers[0].bounds : new Bounds(Vector3.up, Vector3.one * 2f);
                foreach (var renderer in renderers.Skip(1)) bounds.Encapsulate(renderer.bounds);
                var camera = cameraObject.AddComponent<Camera>();
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(0.018f, 0.024f, 0.04f, 1f);
                camera.orthographic = true;
                camera.orthographicSize = Mathf.Max(0.75f, bounds.extents.y * 1.2f);
                camera.transform.position = bounds.center + Vector3.forward * Mathf.Max(3f, bounds.size.magnitude * 2f);
                camera.transform.LookAt(bounds.center);
                camera.targetTexture = texture;
                var light = lightObject.AddComponent<Light>();
                light.type = LightType.Directional;
                light.intensity = 2.6f;
                light.color = new Color(1f, 0.88f, 0.82f);
                light.transform.rotation = Quaternion.Euler(35f, -25f, 0f);
                camera.Render();
                RenderTexture.active = texture;
                readable.ReadPixels(new Rect(0, 0, 768, 768), 0, 0);
                readable.Apply();
                File.WriteAllBytes(outputPath, readable.EncodeToPNG());
            }
            finally
            {
                RenderTexture.active = null;
                UnityEngine.Object.DestroyImmediate(readable);
                texture.Release();
                UnityEngine.Object.DestroyImmediate(texture);
                UnityEngine.Object.DestroyImmediate(cameraObject);
                UnityEngine.Object.DestroyImmediate(lightObject);
                UnityEngine.Object.DestroyImmediate(instance);
            }
        }
    }
}
