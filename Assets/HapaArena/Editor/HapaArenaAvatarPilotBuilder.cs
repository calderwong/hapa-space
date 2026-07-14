using System;
using System.IO;
using System.Linq;
using Hapa.Arena.Content;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Hapa.Arena.Editor
{
    public static class HapaArenaAvatarPilotBuilder
    {
        public const string ModelPath = "Assets/HapaArena/Content/Avatars/Red/Red_ArenaPilot_Rigged.glb";
        public const string ManifestPath = "Assets/HapaArena/Content/Avatars/Red/Red_ArenaPilot_Manifest.json";
        public const string BudgetPath = "Assets/HapaArena/Content/Avatars/Red/Red_ArenaPilot_Budget.json";
        public const string PrefabPath = "Assets/HapaArena/Prefabs/Avatars/Red/Red_ArenaPilot.prefab";
        public const string FallbackPrefabPath = "Assets/HapaArena/Prefabs/Avatars/Red/Red_ArenaPilot_Fallback.prefab";
        public const string ControllerPath = "Assets/HapaArena/Content/Avatars/Red/Red_ArenaPilot.controller";
        public const string MaterialPath = "Assets/HapaArena/Content/Avatars/Red/Red_ArenaPilot_Material.mat";
        public const string FallbackMaterialPath = "Assets/HapaArena/Content/Avatars/Red/Red_ArenaPilot_Fallback_Material.mat";
        public const string AnimationDirectory = "Assets/HapaArena/Content/Avatars/Red/Animations";

        [Serializable]
        private sealed class PilotManifest
        {
            public string avatarCardId = string.Empty;
            public string sourceImageSha256 = string.Empty;
            public string generatedModelSha256 = string.Empty;
            public string riggedModelSha256 = string.Empty;
            public string trellisTaskId = string.Empty;
        }

        [MenuItem("Hapa/Arena/Build Red Avatar Intake Pilot")]
        public static void Build()
        {
            AssetDatabase.ImportAsset(ModelPath, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
            var modelImporter = AssetImporter.GetAtPath(ModelPath);
            if (modelImporter == null)
                throw new FileNotFoundException("The rigged Red pilot GLB has no registered importer.", ModelPath);
            modelImporter.SaveAndReimport();

            var manifestAsset = AssetDatabase.LoadAssetAtPath<TextAsset>(ManifestPath);
            if (manifestAsset == null)
                throw new FileNotFoundException("The Red pilot provenance manifest is missing.", ManifestPath);
            var manifest = JsonUtility.FromJson<PilotManifest>(manifestAsset.text);
            if (manifest == null || string.IsNullOrWhiteSpace(manifest.avatarCardId))
                throw new InvalidDataException("The Red pilot provenance manifest is invalid.");

            var model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
            if (model == null)
                throw new InvalidDataException("Unity did not expose a GameObject for the Red pilot GLB.");
            var clips = AssetDatabase.LoadAllAssetsAtPath(ModelPath)
                .OfType<AnimationClip>()
                .Where(clip => !clip.name.StartsWith("__preview__", StringComparison.Ordinal))
                .ToArray();
            EnsureDirectory(AnimationDirectory);
            var genericClips = clips.Select(EnsureGenericClip).ToArray();

            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (controller == null)
                controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            if (controller.layers.Length == 0)
            {
                AssetDatabase.DeleteAsset(ControllerPath);
                controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            }
            var stateMachine = controller.layers[0].stateMachine;
            foreach (var state in stateMachine.states.Select(child => child.state).ToArray())
                stateMachine.RemoveState(state);
            foreach (var clip in genericClips)
            {
                var canonicalName = CanonicalStateName(clip.name);
                var state = stateMachine.AddState(canonicalName);
                state.motion = clip;
                if (canonicalName == "ArenaIdle") stateMachine.defaultState = state;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(PrefabPath) ?? string.Empty);
            var root = new GameObject("Red_ArenaPilot");
            try
            {
                var instance = PrefabUtility.InstantiatePrefab(model) as GameObject ?? UnityEngine.Object.Instantiate(model);
                instance.name = "GeneratedPresentation";
                instance.transform.SetParent(root.transform, false);
                var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
                if (material == null)
                {
                    material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
                    material.name = "Red_ArenaPilot_Material";
                    AssetDatabase.CreateAsset(material, MaterialPath);
                }
                var charcoal = new Color(0.34f, 0.35f, 0.4f, 1f);
                material.color = charcoal;
                if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", charcoal);
                if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", 0.18f);
                if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.42f);
                foreach (var renderer in instance.GetComponentsInChildren<Renderer>(true))
                    renderer.sharedMaterial = material;
                var animator = root.AddComponent<Animator>();
                animator.runtimeAnimatorController = controller;
                animator.applyRootMotion = false;
                var vfxOrigin = new GameObject("SkillVfxOrigin").transform;
                vfxOrigin.SetParent(root.transform, false);
                vfxOrigin.localPosition = Vector3.up * 1.2f;
                var scaleReference = new GameObject("ArenaScaleReference").transform;
                scaleReference.SetParent(root.transform, false);
                scaleReference.localPosition = Vector3.right;
                var voiceSource = root.AddComponent<AudioSource>();
                voiceSource.playOnAwake = false;
                root.AddComponent<AvatarPresentationHooks>().Configure(animator, vfxOrigin, scaleReference, voiceSource);
                ConfigureColliderAndLod(root, instance);
                root.AddComponent<AvatarAssetProvenance>().Configure(
                    manifest.avatarCardId,
                    manifest.sourceImageSha256,
                    manifest.generatedModelSha256,
                    manifest.riggedModelSha256,
                    manifest.trellisTaskId,
                    false);
                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
            }

            BuildFallback(manifest);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[Hapa Arena] Red intake pilot built with {clips.Length} animation clip(s).");
        }

        private static AnimationClip EnsureGenericClip(AnimationClip source)
        {
            var stateName = CanonicalStateName(source.name);
            var path = $"{AnimationDirectory}/{stateName}.anim";
            var target = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (target == null)
            {
                target = new AnimationClip();
                EditorUtility.CopySerialized(source, target);
                target.name = stateName;
                target.legacy = false;
                AssetDatabase.CreateAsset(target, path);
            }
            else
            {
                EditorUtility.CopySerialized(source, target);
                target.name = stateName;
                target.legacy = false;
                EditorUtility.SetDirty(target);
            }
            return target;
        }

        private static string CanonicalStateName(string clipName)
        {
            foreach (var candidate in new[] { "ArenaIdle", "ArenaMove", "ArenaBasicAttack", "ArenaSkill", "ArenaDisableReturn" })
                if (clipName.Contains(candidate, StringComparison.OrdinalIgnoreCase)) return candidate;
            return clipName;
        }

        private static void ConfigureColliderAndLod(GameObject root, GameObject model)
        {
            var renderers = model.GetComponentsInChildren<Renderer>(true);
            var lod0 = renderers.Where(renderer => renderer.gameObject.name.Contains("_LOD0")).ToArray();
            var lod1 = renderers.Where(renderer => renderer.gameObject.name.Contains("_LOD1")).ToArray();
            var lod2 = renderers.Where(renderer => renderer.gameObject.name.Contains("_LOD2")).ToArray();
            var boundsSources = lod0.Length > 0 ? lod0 : renderers;
            var bounds = boundsSources.Length > 0 ? boundsSources[0].bounds : new Bounds(root.transform.position, new Vector3(1f, 2f, 1f));
            foreach (var renderer in boundsSources.Skip(1)) bounds.Encapsulate(renderer.bounds);
            var collider = root.AddComponent<CapsuleCollider>();
            collider.height = Mathf.Max(0.1f, bounds.size.y);
            collider.radius = Mathf.Max(0.05f, Mathf.Max(bounds.extents.x, bounds.extents.z));
            collider.center = root.transform.InverseTransformPoint(bounds.center);
            var lodGroup = root.AddComponent<LODGroup>();
            if (lod0.Length > 0 && lod1.Length > 0 && lod2.Length > 0)
                lodGroup.SetLODs(new[] { new LOD(0.6f, lod0), new LOD(0.25f, lod1), new LOD(0.01f, lod2) });
            else
                lodGroup.SetLODs(new[] { new LOD(0.01f, renderers) });
            lodGroup.RecalculateBounds();
        }

        private static void BuildFallback(PilotManifest manifest)
        {
            var fallback = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            fallback.name = "Red_ArenaPilot_Fallback";
            try
            {
                fallback.transform.localScale = new Vector3(0.55f, 1f, 0.55f);
                var renderer = fallback.GetComponent<Renderer>();
                var material = AssetDatabase.LoadAssetAtPath<Material>(FallbackMaterialPath);
                if (material == null)
                {
                    material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
                    material.name = "Red_ArenaPilot_Fallback_Material";
                    AssetDatabase.CreateAsset(material, FallbackMaterialPath);
                }
                var red = new Color(0.72f, 0.08f, 0.1f, 1f);
                material.color = red;
                if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", red);
                renderer.sharedMaterial = material;
                fallback.AddComponent<AvatarAssetProvenance>().Configure(
                    manifest.avatarCardId,
                    manifest.sourceImageSha256,
                    manifest.generatedModelSha256,
                    manifest.riggedModelSha256,
                    manifest.trellisTaskId,
                    true,
                    "Generated presentation unavailable, restricted, or failed validation.");
                var label = new GameObject("FallbackLabel").AddComponent<TextMesh>();
                label.text = "RED • FALLBACK TOKEN";
                label.anchor = TextAnchor.MiddleCenter;
                label.alignment = TextAlignment.Center;
                label.characterSize = 0.08f;
                label.fontSize = 48;
                label.color = Color.white;
                label.transform.SetParent(fallback.transform, false);
                label.transform.localPosition = new Vector3(0f, 1.35f, 0.56f);
                label.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                PrefabUtility.SaveAsPrefabAsset(fallback, FallbackPrefabPath);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(fallback);
            }
        }

        private static void EnsureDirectory(string assetPath)
        {
            var projectRoot = Directory.GetParent(Application.dataPath)?.FullName ?? string.Empty;
            var absolute = Path.Combine(projectRoot, assetPath);
            if (!Directory.Exists(absolute)) Directory.CreateDirectory(absolute);
        }
    }
}
