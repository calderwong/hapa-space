using System;
using System.Text;
using UnityEngine;

namespace HapaBlackHorizon.Runtime
{
    [DisallowMultipleComponent]
    public sealed class BuildRecipeReviewConsole : MonoBehaviour
    {
        private readonly StringBuilder builder = new StringBuilder(2048);

        [SerializeField] private string selectedRecipeId;
        [SerializeField] private string renderedText;
        [SerializeField] private int previewCount;
        [SerializeField] private int invalidRecipeCount;
        [SerializeField] private int invalidErrorCount;
        [SerializeField] private bool consoleReady;
        [SerializeField] private bool selectedPreviewHasHash;
        [SerializeField] private bool selectedPreviewHasSourceCards;
        [SerializeField] private bool selectedPreviewRequiresConfirmation;
        [SerializeField] private bool selectedPreviewPromotionDisabled;
        [SerializeField] private bool rejectionDetailVisible;

        private HapaBuildRecipePreviewMarker[] markers = Array.Empty<HapaBuildRecipePreviewMarker>();
        private BuildRecipeValidationResult[] invalidResults = Array.Empty<BuildRecipeValidationResult>();
        private TextMesh consoleText;
        private Renderer panelRenderer;
        private int selectedIndex;

        public bool ConsoleReady => consoleReady;
        public string SelectedRecipeId => selectedRecipeId;
        public string RenderedText => renderedText;
        public int PreviewCount => previewCount;
        public int InvalidRecipeCount => invalidRecipeCount;
        public int InvalidErrorCount => invalidErrorCount;
        public bool SelectedPreviewHasHash => selectedPreviewHasHash;
        public bool SelectedPreviewHasSourceCards => selectedPreviewHasSourceCards;
        public bool SelectedPreviewRequiresConfirmation => selectedPreviewRequiresConfirmation;
        public bool SelectedPreviewPromotionDisabled => selectedPreviewPromotionDisabled;
        public bool RejectionDetailVisible => rejectionDetailVisible;

        public void Configure(
            HapaBuildRecipePreviewMarker[] previewMarkers,
            BuildRecipeValidationReport validationReport,
            bool prefabWritesEnabled,
            bool sceneMutationPersistenceEnabled)
        {
            markers = previewMarkers ?? Array.Empty<HapaBuildRecipePreviewMarker>();
            previewCount = markers.Length;
            invalidResults = CollectInvalidResults(validationReport);
            invalidRecipeCount = invalidResults.Length;
            invalidErrorCount = CountInvalidErrors(invalidResults);

            BuildConsoleSurface();
            WirePreviewSelectors();
            SelectPreviewByIndex(0);
            consoleReady = previewCount > 0 && consoleText != null && !prefabWritesEnabled && !sceneMutationPersistenceEnabled;
        }

        public bool SelectPreview(string recipeId)
        {
            if (string.IsNullOrWhiteSpace(recipeId))
            {
                return false;
            }

            for (var i = 0; i < markers.Length; i++)
            {
                if (markers[i] != null && string.Equals(markers[i].RecipeId, recipeId, StringComparison.OrdinalIgnoreCase))
                {
                    SelectPreviewByIndex(i);
                    return true;
                }
            }

            return false;
        }

        public bool SelectNextPreview()
        {
            if (markers.Length < 2)
            {
                return false;
            }

            SelectPreviewByIndex((selectedIndex + 1) % markers.Length);
            return true;
        }

        private void SelectPreviewByIndex(int index)
        {
            if (markers.Length == 0)
            {
                selectedIndex = 0;
                selectedRecipeId = string.Empty;
                renderedText = "BUILD REVIEW CONSOLE\nno previews available";
                ApplyText();
                return;
            }

            selectedIndex = Mathf.Clamp(index, 0, markers.Length - 1);
            var selected = markers[selectedIndex];
            selectedRecipeId = selected == null ? string.Empty : selected.RecipeId;
            selectedPreviewHasHash = selected != null && !string.IsNullOrWhiteSpace(selected.ValidatorHash);
            selectedPreviewHasSourceCards = selected?.SourceCardIds != null && selected.SourceCardIds.Length > 0;
            selectedPreviewRequiresConfirmation = selected != null && selected.PromotionConfirmationRequired;
            selectedPreviewPromotionDisabled = selected != null && !selected.PromotionEnabled;
            rejectionDetailVisible = invalidRecipeCount > 0 && invalidErrorCount > 0;

            renderedText = BuildConsoleText(selected);
            ApplyText();
            UpdatePanelTint(selected);
        }

        private string BuildConsoleText(HapaBuildRecipePreviewMarker selected)
        {
            builder.Clear();
            builder.AppendLine("BUILD REVIEW CONSOLE");
            builder.Append("selected ").Append(selectedIndex + 1).Append('/').Append(Mathf.Max(1, previewCount)).AppendLine();

            if (selected == null)
            {
                builder.AppendLine("no selected preview");
            }
            else
            {
                builder.Append("recipe ").AppendLine(Safe(selected.RecipeId));
                builder.Append("role ").Append(Safe(selected.RecipeRole)).Append(" / kind ").AppendLine(Safe(selected.RecipeKind));
                builder.Append("target ").AppendLine(Safe(selected.TargetNodeId));
                builder.Append("hash ").AppendLine(Safe(selected.ValidatorHash));
                builder.Append("source ").AppendLine(Join(selected.SourceCardIds));
                builder.Append("gate ").Append(Safe(selected.PromotionGate)).Append(" / enabled ").AppendLine(selected.PromotionEnabled ? "true" : "false");
                builder.Append("review ").AppendLine(Safe(selected.PromotionReviewState));
                builder.Append("confirm ").AppendLine(Shorten(selected.PromotionConfirmationPhrase, 86));
                builder.Append("dest ").AppendLine(Shorten(selected.PromotionProposedDestination, 86));
            }

            builder.AppendLine();
            builder.Append("invalid controls ").Append(invalidRecipeCount).Append(" / errors ").AppendLine(invalidErrorCount.ToString());
            if (invalidResults.Length > 0)
            {
                var invalid = invalidResults[0];
                builder.Append("rejected ").AppendLine(Safe(invalid.id));
                builder.Append("reason ").AppendLine(Shorten(FirstError(invalid), 96));
            }

            builder.AppendLine();
            builder.AppendLine("safety preview-only / prefab writes false / scene mutation false");
            return builder.ToString();
        }

        private void BuildConsoleSurface()
        {
            var panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
            panel.name = "BH_BuildRecipeReviewConsolePanel";
            panel.transform.SetParent(transform, false);
            panel.transform.localPosition = new Vector3(0f, 8.6f, 14f);
            panel.transform.localRotation = Quaternion.Euler(64f, 0f, 0f);
            panel.transform.localScale = new Vector3(18.5f, 0.12f, 8.8f);
            panelRenderer = panel.GetComponent<Renderer>();
            panelRenderer.sharedMaterial = CreateMaterial("Build Review Console Panel", new Color(0.02f, 0.045f, 0.055f), new Color(0.15f, 0.72f, 0.88f));

            var textObject = new GameObject("BH_BuildRecipeReviewConsoleText");
            textObject.transform.SetParent(panel.transform, false);
            textObject.transform.localPosition = new Vector3(0f, 0.11f, 0f);
            textObject.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            consoleText = textObject.AddComponent<TextMesh>();
            consoleText.anchor = TextAnchor.MiddleCenter;
            consoleText.alignment = TextAlignment.Center;
            consoleText.fontSize = 30;
            consoleText.characterSize = 0.055f;
            consoleText.color = new Color(0.74f, 0.97f, 1f);
        }

        private void WirePreviewSelectors()
        {
            for (var i = 0; i < markers.Length; i++)
            {
                var marker = markers[i];
                if (marker == null)
                {
                    continue;
                }

                var selectable = marker.GetComponent<HapaBuildRecipePreviewSelectable>();
                if (selectable == null)
                {
                    selectable = marker.gameObject.AddComponent<HapaBuildRecipePreviewSelectable>();
                }

                selectable.Configure(this, marker);
                var collider = marker.GetComponent<BoxCollider>();
                if (collider == null)
                {
                    collider = marker.gameObject.AddComponent<BoxCollider>();
                }

                collider.center = new Vector3(0f, 2.5f, 0f);
                collider.size = new Vector3(13f, 9f, 13f);
                collider.isTrigger = true;
            }
        }

        private void ApplyText()
        {
            if (consoleText != null)
            {
                consoleText.text = renderedText;
            }
        }

        private void UpdatePanelTint(HapaBuildRecipePreviewMarker selected)
        {
            if (panelRenderer == null || panelRenderer.sharedMaterial == null)
            {
                return;
            }

            var color = selected != null && selected.PromotionConfirmationRequired
                ? new Color(0.05f, 0.18f, 0.21f)
                : new Color(0.08f, 0.08f, 0.1f);
            SetMaterialColor(panelRenderer.sharedMaterial, color);
        }

        private static BuildRecipeValidationResult[] CollectInvalidResults(BuildRecipeValidationReport validationReport)
        {
            var results = validationReport?.results ?? Array.Empty<BuildRecipeValidationResult>();
            var count = 0;
            for (var i = 0; i < results.Length; i++)
            {
                if (results[i] != null && string.Equals(results[i].status, "invalid", StringComparison.OrdinalIgnoreCase))
                {
                    count++;
                }
            }

            var invalid = new BuildRecipeValidationResult[count];
            var index = 0;
            for (var i = 0; i < results.Length; i++)
            {
                if (results[i] != null && string.Equals(results[i].status, "invalid", StringComparison.OrdinalIgnoreCase))
                {
                    invalid[index++] = results[i];
                }
            }

            return invalid;
        }

        private static int CountInvalidErrors(BuildRecipeValidationResult[] invalid)
        {
            var count = 0;
            for (var i = 0; i < invalid.Length; i++)
            {
                count += invalid[i]?.errors?.Length ?? 0;
            }

            return count;
        }

        private static string FirstError(BuildRecipeValidationResult result)
        {
            return result?.errors == null || result.errors.Length == 0
                ? "no error text"
                : result.errors[0];
        }

        private static string Join(string[] values)
        {
            if (values == null || values.Length == 0)
            {
                return "none";
            }

            return string.Join(", ", values);
        }

        private static string Safe(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "unknown" : value;
        }

        private static string Shorten(string value, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "none";
            }

            return value.Length <= maxLength ? value : value.Substring(0, maxLength) + "...";
        }

        private static Material CreateMaterial(string name, Color color, Color emission)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }

            var material = new Material(shader);
            material.name = "BH_" + name;
            SetMaterialColor(material, color);
            if (material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", emission);
            }

            return material;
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
    }

    [DisallowMultipleComponent]
    public sealed class HapaBuildRecipePreviewSelectable : MonoBehaviour
    {
        [SerializeField] private string recipeId;
        private BuildRecipeReviewConsole console;

        public string RecipeId => recipeId;

        public void Configure(BuildRecipeReviewConsole reviewConsole, HapaBuildRecipePreviewMarker marker)
        {
            console = reviewConsole;
            recipeId = marker == null ? string.Empty : marker.RecipeId;
        }

        private void OnMouseDown()
        {
            console?.SelectPreview(recipeId);
        }
    }
}
