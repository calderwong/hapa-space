using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace HapaBlackHorizon.Runtime
{
    [Serializable]
    public sealed class BuildRecipeCandidateDocument
    {
        public string schemaVersion;
        public string generatedAt;
        public string recipeSetId;
        public BuildRecipeCandidate[] recipes = Array.Empty<BuildRecipeCandidate>();

        public BuildRecipeCandidate FindRecipe(string recipeId)
        {
            if (string.IsNullOrWhiteSpace(recipeId) || recipes == null)
            {
                return null;
            }

            for (var i = 0; i < recipes.Length; i++)
            {
                var recipe = recipes[i];
                if (recipe != null && string.Equals(recipe.id, recipeId, StringComparison.OrdinalIgnoreCase))
                {
                    return recipe;
                }
            }

            return null;
        }
    }

    [Serializable]
    public sealed class BuildRecipeCandidate
    {
        public string id;
        public string kind;
        public string role;
        public string targetNodeId;
        public string[] sourceCards = Array.Empty<string>();
        public string[] canonTags = Array.Empty<string>();
        public string palette;
        public BuildRecipeModuleBinding[] modules = Array.Empty<BuildRecipeModuleBinding>();
        public BuildRecipeCandidateProvenance provenance = new BuildRecipeCandidateProvenance();
    }

    [Serializable]
    public sealed class BuildRecipeModuleBinding
    {
        public string moduleId;
        public string parentModuleId;
        public string socket;
        public string symmetry;
        public int count = 1;
        public float scale = 1f;
        public string notes;
    }

    [Serializable]
    public sealed class BuildRecipeCandidateProvenance
    {
        public string author;
        public string intent;
        public string reviewState;
        public string sourcePrompt;
    }

    [Serializable]
    public sealed class BuildModuleLibraryDocument
    {
        public string schemaVersion;
        public string generatedAt;
        public string libraryId;
        public string assetRoot;
        public BuildModuleDefinition[] modules = Array.Empty<BuildModuleDefinition>();

        public BuildModuleDefinition FindModule(string moduleId)
        {
            if (string.IsNullOrWhiteSpace(moduleId) || modules == null)
            {
                return null;
            }

            for (var i = 0; i < modules.Length; i++)
            {
                var module = modules[i];
                if (module != null && string.Equals(module.id, moduleId, StringComparison.OrdinalIgnoreCase))
                {
                    return module;
                }
            }

            return null;
        }
    }

    [Serializable]
    public sealed class BuildModuleDefinition
    {
        public string id;
        public string label;
        public string category;
        public string[] allowedKinds = Array.Empty<string>();
        public string[] roleTags = Array.Empty<string>();
        public string[] canonTags = Array.Empty<string>();
        public string prefabPath;
        public BuildModulePlacement placement = new BuildModulePlacement();
        public BuildModuleSymmetry symmetry = new BuildModuleSymmetry();
        public BuildModuleScaleRange scaleRange = new BuildModuleScaleRange();
        public string costBand;
        public string[] intendedNodeRoles = Array.Empty<string>();
        public string variantDestination;
        public BuildModuleSocket[] socketsProvided = Array.Empty<BuildModuleSocket>();

        public BuildModuleSocketTransformHint FindSocketHint(string socketId)
        {
            return placement?.FindSocketHint(socketId);
        }
    }

    [Serializable]
    public sealed class BuildModuleSocket
    {
        public string id;
        public string[] accepts = Array.Empty<string>();
        public BuildModuleTransform transform = new BuildModuleTransform();
    }

    [Serializable]
    public sealed class BuildModulePlacement
    {
        public string forwardAxis;
        public string upAxis;
        public BuildModuleTransform previewTransform = new BuildModuleTransform();
        public float[] previewFootprint = Array.Empty<float>();
        public BuildModuleSocketTransformHint[] socketTransformHints = Array.Empty<BuildModuleSocketTransformHint>();

        public BuildModuleSocketTransformHint FindSocketHint(string socketId)
        {
            if (string.IsNullOrWhiteSpace(socketId) || socketTransformHints == null)
            {
                return null;
            }

            for (var i = 0; i < socketTransformHints.Length; i++)
            {
                var hint = socketTransformHints[i];
                if (hint != null && string.Equals(hint.socketId, socketId, StringComparison.OrdinalIgnoreCase))
                {
                    return hint;
                }
            }

            return null;
        }
    }

    [Serializable]
    public sealed class BuildModuleSocketTransformHint
    {
        public string socketId;
        public float[] position = Array.Empty<float>();
        public float[] rotation = Array.Empty<float>();
        public float[] scale = Array.Empty<float>();
    }

    [Serializable]
    public sealed class BuildModuleTransform
    {
        public float[] position = Array.Empty<float>();
        public float[] rotation = Array.Empty<float>();
        public float[] scale = Array.Empty<float>();
    }

    [Serializable]
    public sealed class BuildModuleSymmetry
    {
        public string mode;
        public string axis;
        public int radialCountHint;
    }

    [Serializable]
    public sealed class BuildModuleScaleRange
    {
        public float min = 0.25f;
        public float @default = 1f;
        public float max = 2f;
    }

    [DisallowMultipleComponent]
    public sealed class BuildRecipePreviewAssembler : MonoBehaviour
    {
        private const string GeneratedRecipeCandidatesPath = "Assets/HapaBlackHorizon/Data/Generated/build_recipe_candidates.json";
        private const string GeneratedModuleLibraryPath = "Assets/HapaBlackHorizon/Data/Generated/module_library.json";
        private const string PreviewRootName = "BH_BuildRecipePreviews_NonPersistent";

        [SerializeField] private TextAsset recipeCandidatesAsset;
        [SerializeField] private TextAsset moduleLibraryAsset;
        [SerializeField] private int maxPreviewRecipes = 3;
        [SerializeField] private float previewSpacing = 28f;
        [SerializeField] private bool prefabWritesEnabled;
        [SerializeField] private bool sceneMutationPersistenceEnabled;

        private readonly List<HapaBuildRecipePreviewMarker> previewMarkers = new List<HapaBuildRecipePreviewMarker>();
        private readonly List<TextMesh> rejectionNotices = new List<TextMesh>();

        private Transform previewRoot;
        private Material ghostMaterial;
        private Material rejectedMaterial;

        public BuildRecipeCandidateDocument CurrentRecipes { get; private set; }
        public BuildModuleLibraryDocument CurrentModuleLibrary { get; private set; }
        public BuildRecipePromotionProtocolDocument CurrentPromotionProtocol { get; private set; }
        public BuildRecipeReviewConsole ReviewConsole { get; private set; }
        public int PreviewedRecipeCount { get; private set; }
        public int PreviewModuleInstanceCount { get; private set; }
        public int RejectedRecipeCount { get; private set; }
        public int RejectionNoticeCount => rejectionNotices.Count;
        public bool PrefabWritesEnabled => prefabWritesEnabled;
        public bool SceneMutationPersistenceEnabled => sceneMutationPersistenceEnabled;
        public bool PromotionProtocolLoaded => CurrentPromotionProtocol != null && CurrentPromotionProtocol.reviewQueue != null;
        public bool PromotionProtocolSafeMode => CurrentPromotionProtocol != null && CurrentPromotionProtocol.safeMode;
        public bool PromotionProtocolRequiresHumanConfirmation => CurrentPromotionProtocol != null && CurrentPromotionProtocol.requiresHumanConfirmation;
        public bool PromotionProtocolMutationDisabled => CurrentPromotionProtocol?.summary?.mutationDisabled ?? false;
        public int PromotionReviewEntryCount => CurrentPromotionProtocol?.summary?.reviewEntries ?? CurrentPromotionProtocol?.reviewQueue?.Length ?? 0;
        public int PromotionEnabledCount => CurrentPromotionProtocol?.summary?.promotionEnabled ?? 0;
        public int PromotionHumanConfirmationRequiredCount => CurrentPromotionProtocol?.summary?.humanConfirmationRequired ?? 0;
        public string LastSummary { get; private set; } = "standby";

        public void BuildPreviews(
            BuildRecipeValidationReport validationReport,
            Transform parent,
            BuildRecipePromotionProtocolDocument promotionProtocol = null)
        {
            ClearPreviewRoot();

            PreviewedRecipeCount = 0;
            PreviewModuleInstanceCount = 0;
            RejectedRecipeCount = 0;
            previewMarkers.Clear();
            rejectionNotices.Clear();
            CurrentPromotionProtocol = promotionProtocol;
            ReviewConsole = null;

            CurrentRecipes = LoadRecipes();
            CurrentModuleLibrary = LoadModuleLibrary();

            previewRoot = new GameObject(PreviewRootName).transform;
            previewRoot.SetParent(parent != null ? parent : transform, false);
            previewRoot.localPosition = new Vector3(0f, 0.5f, 78f);

            if (validationReport?.results == null || CurrentRecipes == null || CurrentModuleLibrary == null)
            {
                LastSummary = "recipe preview unavailable";
                return;
            }

            var previewIndex = 0;
            var rejectionIndex = 0;
            for (var i = 0; i < validationReport.results.Length; i++)
            {
                var result = validationReport.results[i];
                if (result == null)
                {
                    continue;
                }

                if (string.Equals(result.status, "valid", StringComparison.OrdinalIgnoreCase) &&
                    previewIndex < maxPreviewRecipes)
                {
                    var recipe = CurrentRecipes.FindRecipe(result.id);
                    if (recipe != null)
                    {
                        var root = CreatePreviewRecipe(recipe, result, previewIndex);
                        if (root != null)
                        {
                            PreviewedRecipeCount++;
                            previewIndex++;
                        }
                    }
                }
                else if (string.Equals(result.status, "invalid", StringComparison.OrdinalIgnoreCase))
                {
                    CreateRejectedRecipeNotice(result, rejectionIndex);
                    RejectedRecipeCount++;
                    rejectionIndex++;
                }
            }

            BuildReviewConsole(validationReport);
            LastSummary = $"previews {PreviewedRecipeCount} / rejected {RejectedRecipeCount} / modules {PreviewModuleInstanceCount}";
        }

        private void BuildReviewConsole(BuildRecipeValidationReport validationReport)
        {
            if (previewRoot == null || validationReport == null)
            {
                return;
            }

            ReviewConsole = previewRoot.gameObject.AddComponent<BuildRecipeReviewConsole>();
            ReviewConsole.Configure(
                previewMarkers.ToArray(),
                validationReport,
                prefabWritesEnabled,
                sceneMutationPersistenceEnabled);
        }

        private Transform CreatePreviewRecipe(BuildRecipeCandidate recipe, BuildRecipeValidationResult result, int previewIndex)
        {
            var root = new GameObject("BH_BuildRecipePreview_" + SanitizeName(recipe.id)).transform;
            root.SetParent(previewRoot, false);
            var previewSlots = Mathf.Max(1, maxPreviewRecipes);
            var centeredIndex = previewIndex - ((previewSlots - 1) * 0.5f);
            var yaw = previewSlots == 1 ? 0f : Mathf.Lerp(-18f, 18f, previewIndex / (float)(previewSlots - 1));
            root.localPosition = new Vector3(centeredIndex * previewSpacing, 0f, 0f);
            root.localRotation = Quaternion.Euler(0f, yaw, 0f);

            var promotionEntry = CurrentPromotionProtocol?.FindEntry(recipe.id);
            var marker = root.gameObject.AddComponent<HapaBuildRecipePreviewMarker>();
            marker.Configure(
                recipe.id,
                recipe.kind,
                recipe.role,
                recipe.targetNodeId,
                result.status,
                result.recipeHash,
                result.trianglesLod0Estimate,
                result.moduleBindings,
                recipe.sourceCards,
                prefabWritesEnabled,
                sceneMutationPersistenceEnabled,
                CurrentPromotionProtocol,
                promotionEntry);
            previewMarkers.Add(marker);

            var spawnedByModule = new Dictionary<string, Transform>(StringComparer.OrdinalIgnoreCase);
            var modules = recipe.modules ?? Array.Empty<BuildRecipeModuleBinding>();
            for (var i = 0; i < modules.Length; i++)
            {
                var binding = modules[i];
                var module = CurrentModuleLibrary.FindModule(binding?.moduleId);
                if (binding == null || module == null)
                {
                    continue;
                }

                var count = Mathf.Max(1, binding.count);
                for (var copy = 0; copy < count; copy++)
                {
                    var parent = ResolveModuleParent(root, spawnedByModule, binding.parentModuleId);
                    var instance = InstantiateModule(module, parent);
                    instance.name = "PreviewModule_" + SanitizeName(module.id) + "_" + copy.ToString("00");
                    instance.transform.localPosition = ResolveSocketOffset(binding, module, copy, count);
                    instance.transform.localRotation = ResolveSocketRotation(binding, module);
                    instance.transform.localScale = Vector3.one * Mathf.Max(0.05f, binding.scale <= 0f ? 1f : binding.scale);
                    DisablePreviewBehaviours(instance);
                    ApplyGhostMaterial(instance, result.kind, module.category);
                    AddModuleLabel(instance.transform, module.label, module.category);

                    if (!spawnedByModule.ContainsKey(module.id))
                    {
                        spawnedByModule.Add(module.id, instance.transform);
                    }

                    PreviewModuleInstanceCount++;
                }
            }

            AddRecipeLabel(root, recipe, result, promotionEntry);
            return root;
        }

        private Transform ResolveModuleParent(Transform recipeRoot, Dictionary<string, Transform> spawnedByModule, string parentModuleId)
        {
            if (!string.IsNullOrWhiteSpace(parentModuleId) && spawnedByModule.TryGetValue(parentModuleId, out var parent))
            {
                return parent;
            }

            return recipeRoot;
        }

        private GameObject InstantiateModule(BuildModuleDefinition module, Transform parent)
        {
#if UNITY_EDITOR
            if (!string.IsNullOrWhiteSpace(module.prefabPath))
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(module.prefabPath);
                if (prefab != null)
                {
                    return Instantiate(prefab, parent, false);
                }
            }
#endif
            var placeholder = GameObject.CreatePrimitive(PrimitiveType.Cube);
            placeholder.transform.SetParent(parent, false);
            placeholder.transform.localScale = new Vector3(2f, 0.6f, 2f);
            return placeholder;
        }

        private void CreateRejectedRecipeNotice(BuildRecipeValidationResult result, int rejectionIndex)
        {
            var notice = new GameObject("BH_BuildRecipeRejected_" + SanitizeName(result.id));
            notice.transform.SetParent(previewRoot, false);
            notice.transform.localPosition = new Vector3(-previewSpacing, 5f + rejectionIndex * 3.2f, 9f);
            var panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
            panel.name = "BH_RejectedRecipePanel";
            panel.transform.SetParent(notice.transform, false);
            panel.transform.localScale = new Vector3(7.5f, 0.08f, 1.7f);
            panel.transform.localRotation = Quaternion.Euler(68f, 0f, 0f);
            AssignMaterial(panel, RejectedMaterial());

            var label = new GameObject("BH_RejectedRecipeText").AddComponent<TextMesh>();
            label.transform.SetParent(notice.transform, false);
            label.transform.localPosition = new Vector3(0f, 0.25f, 0f);
            label.transform.localRotation = Quaternion.Euler(62f, 0f, 0f);
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.fontSize = 30;
            label.characterSize = 0.055f;
            label.color = new Color(1f, 0.56f, 0.62f);
            label.text = "RECIPE REJECTED\n" + result.id + "\nerrors " + (result.errors?.Length ?? 0) + "\n" + FirstError(result);
            rejectionNotices.Add(label);
        }

        private void AddRecipeLabel(
            Transform root,
            BuildRecipeCandidate recipe,
            BuildRecipeValidationResult result,
            BuildRecipePromotionReviewEntry promotionEntry)
        {
            var label = new GameObject("BH_BuildRecipePreviewLabel").AddComponent<TextMesh>();
            label.transform.SetParent(root, false);
            label.transform.localPosition = new Vector3(0f, 7.2f, -4f);
            label.transform.localRotation = Quaternion.Euler(62f, 0f, 0f);
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.fontSize = 34;
            label.characterSize = 0.07f;
            label.color = new Color(0.76f, 0.96f, 1f);
            var gate = promotionEntry == null ? "human_review_required" : promotionEntry.gate;
            var reviewStatus = promotionEntry == null ? "review protocol missing" : promotionEntry.status;
            label.text = "VALIDATED PREVIEW\n" +
                         recipe.role + " " + recipe.kind + "\n" +
                         "modules " + result.moduleInstances + " / tri " + result.trianglesLod0Estimate + "\n" +
                         "hash " + result.recipeHash + "\n" +
                         "gate " + gate + "\n" +
                         reviewStatus + " / promotion disabled";
        }

        private void AddModuleLabel(Transform moduleRoot, string labelText, string category)
        {
            if (string.IsNullOrWhiteSpace(labelText))
            {
                return;
            }

            var label = new GameObject("BH_PreviewModuleLabel").AddComponent<TextMesh>();
            label.transform.SetParent(moduleRoot, false);
            label.transform.localPosition = new Vector3(0f, 2.2f, 0f);
            label.transform.localRotation = Quaternion.Euler(60f, 0f, 0f);
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.fontSize = 22;
            label.characterSize = 0.045f;
            label.color = ResolveGhostColor(category);
            label.text = labelText;
        }

        private Vector3 ResolveSocketOffset(BuildRecipeModuleBinding binding, BuildModuleDefinition module, int index, int count)
        {
            var hint = ResolveSocketHint(binding, module);
            var spread = count <= 1 ? 0f : (index - (count - 1) * 0.5f) * 5.2f;
            if (hint != null)
            {
                return ToVector3(hint.position, Vector3.zero) + new Vector3(spread, 0f, 0f);
            }

            var socket = binding == null ? string.Empty : binding.socket;
            var category = module == null ? string.Empty : module.category;
            var key = SanitizeName(socket);
            switch (key)
            {
                case "aft":
                    return new Vector3(spread, 0f, -5.2f);
                case "dorsal":
                    return new Vector3(spread, 4.4f, 0.5f);
                case "interior":
                    return new Vector3(spread, 1.2f, 3.8f);
                case "signal":
                    return new Vector3(spread, 3.2f, 0f);
                case "ringa":
                    return new Vector3(-7.8f + spread, 0.4f, 0f);
                case "ringb":
                    return new Vector3(7.8f + spread, 0.4f, 0f);
                case "localpanel":
                    return new Vector3(spread, 1.4f, 3.2f);
                case "halo":
                    return new Vector3(spread, 2.6f, 0f);
                case "root":
                    return Vector3.zero;
                default:
                    return new Vector3(spread, CategoryHeight(category), 2.8f + index * 1.2f);
            }
        }

        private Quaternion ResolveSocketRotation(BuildRecipeModuleBinding binding, BuildModuleDefinition module)
        {
            var hint = ResolveSocketHint(binding, module);
            if (hint != null)
            {
                return Quaternion.Euler(ToVector3(hint.rotation, Vector3.zero));
            }

            var socket = binding == null ? string.Empty : binding.socket;
            var key = SanitizeName(socket);
            switch (key)
            {
                case "aft":
                    return Quaternion.Euler(0f, 180f, 0f);
                case "ringa":
                    return Quaternion.Euler(0f, -35f, 0f);
                case "ringb":
                    return Quaternion.Euler(0f, 35f, 0f);
                default:
                    return Quaternion.identity;
            }
        }

        private BuildModuleSocketTransformHint ResolveSocketHint(BuildRecipeModuleBinding binding, BuildModuleDefinition module)
        {
            if (binding == null)
            {
                return null;
            }

            var parentModule = CurrentModuleLibrary?.FindModule(binding.parentModuleId);
            return parentModule?.FindSocketHint(binding.socket) ?? module?.FindSocketHint(binding.socket);
        }

        private static Vector3 ToVector3(float[] values, Vector3 fallback)
        {
            return values == null || values.Length < 3
                ? fallback
                : new Vector3(values[0], values[1], values[2]);
        }

        private float CategoryHeight(string category)
        {
            switch (SanitizeName(category))
            {
                case "sensor":
                    return 3.4f;
                case "fx":
                    return 4.6f;
                case "panel":
                    return 1.2f;
                case "artifact":
                    return 2.8f;
                default:
                    return 0.8f;
            }
        }

        private void ApplyGhostMaterial(GameObject instance, string kind, string category)
        {
            var material = GhostMaterial(ResolveGhostColor(kind + category));
            var renderers = instance.GetComponentsInChildren<Renderer>(true);
            for (var i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] == null || renderers[i].GetComponent<TextMesh>() != null)
                {
                    continue;
                }

                renderers[i].sharedMaterial = material;
                renderers[i].shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderers[i].receiveShadows = false;
            }
        }

        private static void DisablePreviewBehaviours(GameObject instance)
        {
            var behaviours = instance.GetComponentsInChildren<MonoBehaviour>(true);
            for (var i = 0; i < behaviours.Length; i++)
            {
                var behaviour = behaviours[i];
                if (behaviour == null || behaviour is HapaBuildRecipePreviewMarker)
                {
                    continue;
                }

                behaviour.enabled = false;
            }
        }

        private BuildRecipeCandidateDocument LoadRecipes()
        {
            var json = ReadAssetOrPath(recipeCandidatesAsset, GeneratedRecipeCandidatesPath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }

            var document = JsonUtility.FromJson<BuildRecipeCandidateDocument>(json);
            document.recipes ??= Array.Empty<BuildRecipeCandidate>();
            return document;
        }

        private BuildModuleLibraryDocument LoadModuleLibrary()
        {
            var json = ReadAssetOrPath(moduleLibraryAsset, GeneratedModuleLibraryPath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }

            var document = JsonUtility.FromJson<BuildModuleLibraryDocument>(json);
            document.modules ??= Array.Empty<BuildModuleDefinition>();
            return document;
        }

        private static string ReadAssetOrPath(TextAsset asset, string assetPath)
        {
            if (asset != null)
            {
                return asset.text;
            }

            var absolutePath = ToAbsoluteProjectPath(assetPath);
            return File.Exists(absolutePath) ? File.ReadAllText(absolutePath) : null;
        }

        private static string ToAbsoluteProjectPath(string assetOrAbsolutePath)
        {
            if (Path.IsPathRooted(assetOrAbsolutePath))
            {
                return assetOrAbsolutePath;
            }

            var projectRoot = Directory.GetParent(Application.dataPath)?.FullName;
            return string.IsNullOrEmpty(projectRoot)
                ? assetOrAbsolutePath
                : Path.Combine(projectRoot, assetOrAbsolutePath);
        }

        private void ClearPreviewRoot()
        {
            var existing = transform.Find(PreviewRootName);
            if (existing == null)
            {
                var roots = GetComponentsInChildren<Transform>(true);
                for (var i = 0; i < roots.Length; i++)
                {
                    if (roots[i] != null && roots[i].name == PreviewRootName)
                    {
                        existing = roots[i];
                        break;
                    }
                }
            }

            if (existing != null)
            {
                Destroy(existing.gameObject);
            }
        }

        private Material GhostMaterial(Color color)
        {
            if (ghostMaterial == null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null)
                {
                    shader = Shader.Find("Standard");
                }

                ghostMaterial = new Material(shader);
                ghostMaterial.name = "BH_BuildRecipePreview_GhostMaterial";
            }

            SetMaterialColor(ghostMaterial, color);
            return ghostMaterial;
        }

        private Material RejectedMaterial()
        {
            if (rejectedMaterial == null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null)
                {
                    shader = Shader.Find("Standard");
                }

                rejectedMaterial = new Material(shader);
                rejectedMaterial.name = "BH_BuildRecipePreview_RejectedMaterial";
                SetMaterialColor(rejectedMaterial, new Color(0.42f, 0.04f, 0.09f, 0.72f));
            }

            return rejectedMaterial;
        }

        private static void SetMaterialColor(Material material, Color color)
        {
            if (material == null)
            {
                return;
            }

            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", color);
            }

            if (material.HasProperty("_Color"))
            {
                material.SetColor("_Color", color);
            }
        }

        private static void AssignMaterial(GameObject target, Material material)
        {
            var renderer = target == null ? null : target.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = material;
            }
        }

        private static Color ResolveGhostColor(string key)
        {
            key = SanitizeName(key);
            if (key.Contains("station") || key.Contains("artifact") || key.Contains("archive"))
            {
                return new Color(0.86f, 0.58f, 1f, 0.62f);
            }

            if (key.Contains("sensor") || key.Contains("telemetry"))
            {
                return new Color(0.28f, 0.96f, 1f, 0.62f);
            }

            if (key.Contains("engine") || key.Contains("fx"))
            {
                return new Color(1f, 0.76f, 0.32f, 0.62f);
            }

            return new Color(0.58f, 0.92f, 0.82f, 0.62f);
        }

        private static string FirstError(BuildRecipeValidationResult result)
        {
            if (result?.errors == null || result.errors.Length == 0 || string.IsNullOrWhiteSpace(result.errors[0]))
            {
                return "no error text";
            }

            var error = result.errors[0];
            return error.Length <= 64 ? error : error.Substring(0, 64) + "...";
        }

        private static string SanitizeName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "unknown";
            }

            var chars = new char[value.Length];
            var count = 0;
            for (var i = 0; i < value.Length; i++)
            {
                var c = value[i];
                if (char.IsLetterOrDigit(c))
                {
                    chars[count++] = char.ToLowerInvariant(c);
                }
            }

            return count == 0 ? "unknown" : new string(chars, 0, count);
        }
    }

    [DisallowMultipleComponent]
    public sealed class HapaBuildRecipePreviewMarker : MonoBehaviour
    {
        [SerializeField] private string recipeId;
        [SerializeField] private string status;
        [SerializeField] private string validatorHash;
        [SerializeField] private int trianglesLod0Estimate;
        [SerializeField] private int moduleBindings;
        [SerializeField] private string sourceCardId;

        public string RecipeId => recipeId;
        public string Status => status;
        public string ValidatorHash => validatorHash;
        public int TrianglesLod0Estimate => trianglesLod0Estimate;
        public int ModuleBindings => moduleBindings;
        public string SourceCardId => sourceCardId;
        public string[] SourceCardIds => sourceCardIds;
        public string RecipeKind => recipeKind;
        public string RecipeRole => recipeRole;
        public string TargetNodeId => targetNodeId;
        public bool PromotionEligibleForReview => promotionEligibleForReview;
        public bool PromotionEnabled => promotionEnabled;
        public string PromotionGate => promotionGate;
        public string PromotionGateReason => promotionGateReason;
        public bool PromotionProtocolMatched => promotionProtocolMatched;
        public bool PromotionConfirmationRequired => promotionConfirmationRequired;
        public string PromotionProtocolId => promotionProtocolId;
        public string PromotionReviewState => promotionReviewState;
        public string PromotionConfirmationPhrase => promotionConfirmationPhrase;
        public string PromotionProposedDestination => promotionProposedDestination;
        public string PromotionReviewerRole => promotionReviewerRole;

        public void Configure(
            string id,
            string kind,
            string role,
            string nodeId,
            string validationStatus,
            string hash,
            int triangleEstimate,
            int bindings,
            string[] cards,
            bool prefabWritesEnabled,
            bool sceneMutationPersistenceEnabled,
            BuildRecipePromotionProtocolDocument promotionProtocol = null,
            BuildRecipePromotionReviewEntry promotionEntry = null)
        {
            recipeId = id;
            recipeKind = kind ?? string.Empty;
            recipeRole = role ?? string.Empty;
            targetNodeId = nodeId ?? string.Empty;
            status = validationStatus;
            validatorHash = hash;
            trianglesLod0Estimate = triangleEstimate;
            moduleBindings = bindings;
            sourceCardIds = cards ?? Array.Empty<string>();
            sourceCardId = sourceCardIds.Length == 0 ? string.Empty : sourceCardIds[0];
            promotionEnabled = false;
            promotionEligibleForReview =
                string.Equals(validationStatus, "valid", StringComparison.OrdinalIgnoreCase) &&
                !prefabWritesEnabled &&
                !sceneMutationPersistenceEnabled;
            promotionGate = promotionEligibleForReview ? "human_review_required" : "not_eligible";
            promotionGateReason = promotionEligibleForReview
                ? "Validated preview only. Promotion is disabled until explicit human confirmation is recorded."
                : "Preview is not eligible for promotion review.";
            promotionProtocolId = promotionProtocol?.protocolId ?? string.Empty;
            promotionProtocolMatched = promotionEntry != null;
            promotionConfirmationRequired = promotionEligibleForReview &&
                                            (promotionEntry?.humanConfirmationRequired ??
                                             (promotionProtocol?.requiresHumanConfirmation ?? false));
            promotionReviewState = promotionEntry?.status ??
                                   (promotionEligibleForReview ? "awaiting_human_confirmation" : "not_eligible");
            promotionConfirmationPhrase = promotionEntry?.confirmationPhrase ?? promotionProtocol?.confirmationPhrase ?? string.Empty;
            promotionProposedDestination = promotionEntry?.proposedDestination ?? string.Empty;
            promotionReviewerRole = promotionEntry?.reviewerRole ?? "Human canon/build reviewer";

            if (promotionEntry == null)
            {
                if (promotionEligibleForReview && promotionProtocol != null)
                {
                    promotionGate = "human_review_missing";
                    promotionGateReason = "Promotion protocol loaded, but this valid preview has no matching review entry.";
                }

                return;
            }

            promotionEligibleForReview = promotionEligibleForReview && promotionEntry.eligibleForReview;
            promotionEnabled = promotionEntry.promotionEnabled &&
                               promotionProtocol != null &&
                               promotionProtocol.promotionEnabled &&
                               !promotionEntry.humanConfirmationRequired &&
                               !prefabWritesEnabled &&
                               !sceneMutationPersistenceEnabled;
            promotionGate = string.IsNullOrWhiteSpace(promotionEntry.gate) ? promotionGate : promotionEntry.gate;
            promotionGateReason = string.IsNullOrWhiteSpace(promotionEntry.gateReason)
                ? promotionGateReason
                : promotionEntry.gateReason;
        }

        [SerializeField] private string recipeKind;
        [SerializeField] private string recipeRole;
        [SerializeField] private string targetNodeId;
        [SerializeField] private string[] sourceCardIds = Array.Empty<string>();
        [SerializeField] private bool promotionEligibleForReview;
        [SerializeField] private bool promotionEnabled;
        [SerializeField] private string promotionGate;
        [SerializeField] private string promotionGateReason;
        [SerializeField] private bool promotionProtocolMatched;
        [SerializeField] private bool promotionConfirmationRequired;
        [SerializeField] private string promotionProtocolId;
        [SerializeField] private string promotionReviewState;
        [SerializeField] private string promotionConfirmationPhrase;
        [SerializeField] private string promotionProposedDestination;
        [SerializeField] private string promotionReviewerRole;
    }
}
