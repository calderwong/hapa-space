using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace HapaBlackHorizon.Runtime
{
    [Serializable]
    public sealed class PlayableMatchLoopV3Document
    {
        public string schemaVersion;
        public string generatedAt;
        public string loopId;
        public string truthStatus;
        public PlayableMatchLoopV3Safety safety = new PlayableMatchLoopV3Safety();
        public PlayableMatchLoopV3Summary summary = new PlayableMatchLoopV3Summary();
        public PlayableMatchLoopV3Choice[] choices = Array.Empty<PlayableMatchLoopV3Choice>();
        public PlayableMatchLoopV3RuntimeContract unityRuntimeContract = new PlayableMatchLoopV3RuntimeContract();
        public PlayableMatchLoopV3AcceptanceProof acceptanceProof = new PlayableMatchLoopV3AcceptanceProof();
    }

    [Serializable]
    public sealed class PlayableMatchLoopV3Safety
    {
        public bool proposalOnly;
        public bool matchStateOnly;
        public bool reviewPaused;
        public bool canonArtifactOwnershipMutation;
        public bool canonFleetMutation;
        public bool repositoryMutation;
        public bool serviceExecution;
        public bool credentialAccess;
        public bool unitySceneMutation;
        public bool prefabWrites;
        public bool generatedAssetPromotion;
        public bool winLossAuthority;
    }

    [Serializable]
    public sealed class PlayableMatchLoopV3Summary
    {
        public int choiceCount;
        public int visibleChoiceTarget;
        public int resourceFeedbackTarget;
        public int orbitFeedbackTarget;
        public float startPhaseDegrees;
        public string reviewPauseState;
        public string unityController;
    }

    [Serializable]
    public sealed class PlayableMatchLoopV3Choice
    {
        public string id;
        public string title;
        public string kind;
        public string[] sourceCardIds = Array.Empty<string>();
        public string[] sourceCardLabels = Array.Empty<string>();
        public PlayableMatchLoopV3ResourceDelta resourceDelta = new PlayableMatchLoopV3ResourceDelta();
        public int artifactPressureDelta;
        public float orbitPhaseDeltaDegrees;
        public float previewOrbitPhaseDegrees;
        public string feedbackLabel;
        public PlayableMatchLoopV3Visual visual = new PlayableMatchLoopV3Visual();
        public PlayableMatchLoopV3ChoiceSafety safety = new PlayableMatchLoopV3ChoiceSafety();
    }

    [Serializable]
    public sealed class PlayableMatchLoopV3ResourceDelta
    {
        public int compute;
        public int storage;
        public int time;
        public int love;
        public int truth;
        public int conviction;

        public int[] Values => new[] { compute, storage, time, love, truth, conviction };
    }

    [Serializable]
    public sealed class PlayableMatchLoopV3Visual
    {
        public string caseColor;
        public float orbitArcRadius;
        public int cardLane;
    }

    [Serializable]
    public sealed class PlayableMatchLoopV3ChoiceSafety
    {
        public bool proposalOnly;
        public bool reviewPausedAfterChoice;
        public bool canonArtifactOwnershipMutation;
        public bool canonFleetMutation;
        public bool winLossAuthority;
    }

    [Serializable]
    public sealed class PlayableMatchLoopV3RuntimeContract
    {
        public string controllerScript;
        public string generatedDataPath;
        public string surfaceName;
        public string[] visibleElements = Array.Empty<string>();
        public string[] acceptedWrites = Array.Empty<string>();
        public string[] forbiddenWrites = Array.Empty<string>();
    }

    [Serializable]
    public sealed class PlayableMatchLoopV3AcceptanceProof
    {
        public bool threeChoices;
        public bool visibleOrbitFeedback;
        public bool visibleResourceFeedback;
        public bool proposalOnly;
        public bool reviewPaused;
        public bool canonArtifactOwnershipMutationDisabled;
        public bool canonFleetMutationDisabled;
    }

    [DisallowMultipleComponent]
    public sealed class PlayableMatchLoopV3Controller : MonoBehaviour
    {
        private const string GeneratedPath = "Assets/HapaBlackHorizon/Data/Generated/phase4_playable_match_loop_v3.json";
        private const string SurfaceRootName = "BH_PlayableMatchLoopV3_Surface";

        private static readonly string[] ResourceNames =
        {
            "compute",
            "storage",
            "time",
            "love",
            "truth",
            "conviction"
        };

        private static readonly Color[] ResourceColors =
        {
            new Color(0.37f, 0.91f, 1f),
            new Color(0.95f, 0.76f, 0.31f),
            new Color(0.55f, 0.84f, 1f),
            new Color(1f, 0.44f, 0.78f),
            new Color(0.37f, 0.95f, 0.78f),
            new Color(1f, 0.6f, 0.31f)
        };

        [SerializeField] private TextAsset matchLoopAsset;
        [SerializeField] private string[] matchLoopSearchPaths = { GeneratedPath };
        [SerializeField] private Transform visualRootParent;
        [SerializeField] private Transform artifactCenter;
        [SerializeField] private bool enableStandaloneSurface = true;
        [SerializeField] private bool autoCycleChoices = true;
        [SerializeField] private float cycleSeconds = 3.5f;

        private readonly List<ChoiceVisualBinding> choiceVisuals = new List<ChoiceVisualBinding>();
        private PlayableMatchLoopV3Document document;
        private Transform surfaceRoot;
        private TextMesh reviewPauseLabel;
        private int activeChoiceIndex;
        private bool loadAttempted;

        public PlayableMatchLoopV3Document CurrentLoop => document;
        public bool Loaded => document != null && document.choices != null && document.choices.Length > 0;
        public int ChoiceCount => document?.choices?.Length ?? 0;
        public int VisibleChoiceCount => CountActiveChoiceCards();
        public int VisibleResourceFeedbackCount => CountActiveResourceBars();
        public int VisibleOrbitFeedbackCount => CountActiveOrbitArcs();
        public int ChoicesWithCompleteFeedback => CountChoicesWithCompleteFeedback();
        public bool ProposalOnly => document != null && document.safety != null && document.safety.proposalOnly;
        public bool ReviewPaused => document != null && document.safety != null && document.safety.reviewPaused;
        public bool CanonArtifactOwnershipMutationDisabled => document != null && document.safety != null && !document.safety.canonArtifactOwnershipMutation;
        public bool CanonFleetMutationDisabled => document != null && document.safety != null && !document.safety.canonFleetMutation;
        public bool RuntimeMutationSafe =>
            document != null &&
            document.safety != null &&
            !document.safety.repositoryMutation &&
            !document.safety.serviceExecution &&
            !document.safety.credentialAccess &&
            !document.safety.unitySceneMutation &&
            !document.safety.prefabWrites &&
            !document.safety.generatedAssetPromotion &&
            !document.safety.winLossAuthority;

        public void Configure(Transform parent, Transform artifact)
        {
            if (!enableStandaloneSurface)
            {
                ClearExistingSurface();
                return;
            }

            visualRootParent = parent != null ? parent : visualRootParent;
            artifactCenter = artifact != null ? artifact : artifactCenter;
            EnsureLoaded();
            BuildVisuals();
        }

        public void DisableAndClearVisuals()
        {
            enableStandaloneSurface = false;
            autoCycleChoices = false;
            ClearExistingSurface();
            enabled = false;
        }

        public void ApplyChoice(int index)
        {
            if (!Loaded)
            {
                return;
            }

            activeChoiceIndex = Mathf.Clamp(index, 0, document.choices.Length - 1);
            UpdateVisualState();
        }

        private void Start()
        {
            if (!enableStandaloneSurface)
            {
                return;
            }

            EnsureLoaded();
            BuildVisuals();
        }

        private void Update()
        {
            if (!enableStandaloneSurface)
            {
                return;
            }

            if (!Loaded || choiceVisuals.Count == 0)
            {
                return;
            }

            if (autoCycleChoices && cycleSeconds > 0.1f)
            {
                var nextIndex = Mathf.FloorToInt(Time.time / cycleSeconds) % choiceVisuals.Count;
                if (nextIndex != activeChoiceIndex)
                {
                    activeChoiceIndex = nextIndex;
                }
            }

            UpdateVisualState();
            BillboardLabels();
        }

        private void EnsureLoaded()
        {
            if (document != null || loadAttempted)
            {
                return;
            }

            loadAttempted = true;
            var json = matchLoopAsset != null ? matchLoopAsset.text : ReadFirstAvailable();
            if (string.IsNullOrWhiteSpace(json))
            {
                document = null;
                return;
            }

            document = JsonUtility.FromJson<PlayableMatchLoopV3Document>(json);
            Normalize(document);
        }

        private string ReadFirstAvailable()
        {
            if (matchLoopSearchPaths == null || matchLoopSearchPaths.Length == 0)
            {
                matchLoopSearchPaths = new[] { GeneratedPath };
            }

            for (var i = 0; i < matchLoopSearchPaths.Length; i++)
            {
                var candidate = matchLoopSearchPaths[i];
                if (string.IsNullOrWhiteSpace(candidate))
                {
                    continue;
                }

                var absolutePath = ToAbsoluteProjectPath(candidate);
                if (File.Exists(absolutePath))
                {
                    return File.ReadAllText(absolutePath);
                }
            }

            return null;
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

        private void BuildVisuals()
        {
            if (!Loaded)
            {
                return;
            }

            ClearExistingSurface();

            var parent = visualRootParent != null ? visualRootParent : transform;
            var root = new GameObject(SurfaceRootName);
            surfaceRoot = root.transform;
            surfaceRoot.SetParent(parent, false);
            surfaceRoot.position = artifactCenter != null ? artifactCenter.position : transform.position;

            choiceVisuals.Clear();
            var choices = document.choices ?? Array.Empty<PlayableMatchLoopV3Choice>();
            for (var i = 0; i < choices.Length; i++)
            {
                choiceVisuals.Add(CreateChoiceVisual(i, choices[i]));
            }

            reviewPauseLabel = CreateLabel(
                "BH_MatchLoopV3_ReviewPause",
                surfaceRoot,
                "MATCH LOOP V3\nproposal-only / review paused",
                new Vector3(0f, 9.5f, -8.5f),
                new Color(0.85f, 0.95f, 1f),
                0.42f,
                TextAnchor.MiddleCenter);

            UpdateVisualState();
        }

        private ChoiceVisualBinding CreateChoiceVisual(int index, PlayableMatchLoopV3Choice choice)
        {
            var angle = (Mathf.PI * 2f / Mathf.Max(1, ChoiceCount)) * index + Mathf.PI * 0.35f;
            var position = new Vector3(Mathf.Cos(angle) * 17f, 5.2f + index * 0.55f, Mathf.Sin(angle) * 17f);
            var caseColor = ParseColor(choice?.visual?.caseColor, ResourceColors[index % ResourceColors.Length]);

            var root = new GameObject("BH_MatchChoice_" + Sanitize(choice?.id, index));
            root.transform.SetParent(surfaceRoot, false);
            root.transform.localPosition = position;
            root.transform.LookAt(surfaceRoot.position);

            var card = GameObject.CreatePrimitive(PrimitiveType.Cube);
            card.name = "BH_MatchChoiceCard_" + Sanitize(choice?.id, index);
            card.transform.SetParent(root.transform, false);
            card.transform.localScale = new Vector3(5.2f, 0.12f, 3.35f);
            card.GetComponent<Renderer>().sharedMaterial = CreateMaterial("BH_MatchChoiceCase_" + index, caseColor, caseColor * 1.4f);

            var title = CreateLabel(
                "BH_MatchChoiceLabel_" + Sanitize(choice?.id, index),
                root.transform,
                ShortChoiceLabel(choice, index),
                new Vector3(0f, 0.62f, -1.82f),
                Color.white,
                0.22f,
                TextAnchor.MiddleCenter);

            var feedback = CreateLabel(
                "BH_MatchChoiceFeedback_" + Sanitize(choice?.id, index),
                root.transform,
                "orbit +" + Mathf.RoundToInt(choice?.orbitPhaseDeltaDegrees ?? 0f) +
                " / artifact +" + (choice?.artifactPressureDelta ?? 0),
                new Vector3(0f, 0.62f, 1.8f),
                new Color(0.78f, 0.94f, 1f),
                0.18f,
                TextAnchor.MiddleCenter);

            var resourceBars = new List<Transform>();
            var deltas = choice?.resourceDelta?.Values ?? new int[ResourceNames.Length];
            for (var i = 0; i < ResourceNames.Length; i++)
            {
                var bar = GameObject.CreatePrimitive(PrimitiveType.Cube);
                bar.name = "BH_MatchResource_" + ResourceNames[i] + "_" + Sanitize(choice?.id, index);
                bar.transform.SetParent(root.transform, false);
                var magnitude = Mathf.Max(0.3f, Mathf.Abs(i < deltas.Length ? deltas[i] : 0) * 0.18f + 0.35f);
                bar.transform.localPosition = new Vector3(-2.2f + i * 0.88f, 0.55f, 0.18f);
                bar.transform.localScale = new Vector3(0.42f, 0.2f, magnitude);
                bar.GetComponent<Renderer>().sharedMaterial = CreateMaterial("BH_MatchResource_" + index + "_" + i, ResourceColors[i], ResourceColors[i] * 1.25f);
                resourceBars.Add(bar.transform);
            }

            var arc = CreateOrbitArc(index, choice, caseColor);

            return new ChoiceVisualBinding
            {
                root = root.transform,
                card = card.transform,
                titleLabel = title,
                feedbackLabel = feedback,
                resourceBars = resourceBars,
                orbitArc = arc
            };
        }

        private LineRenderer CreateOrbitArc(int index, PlayableMatchLoopV3Choice choice, Color color)
        {
            var arcObject = new GameObject("BH_MatchOrbitFeedbackArc_" + Sanitize(choice?.id, index));
            arcObject.transform.SetParent(surfaceRoot, false);
            var line = arcObject.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.loop = true;
            line.positionCount = 80;
            line.widthMultiplier = 0.16f;
            line.sharedMaterial = CreateMaterial("BH_MatchOrbitArc_" + index, color, color * 1.7f);
            var radius = Mathf.Max(5f, choice?.visual?.orbitArcRadius ?? (7.5f + index));
            for (var i = 0; i < line.positionCount; i++)
            {
                var t = (float)i / line.positionCount * Mathf.PI * 2f;
                line.SetPosition(i, new Vector3(Mathf.Cos(t) * radius, 0.28f + index * 0.12f, Mathf.Sin(t) * radius));
            }

            return line;
        }

        private TextMesh CreateLabel(string objectName, Transform parent, string text, Vector3 localPosition, Color color, float size, TextAnchor anchor)
        {
            var labelObject = new GameObject(objectName);
            labelObject.transform.SetParent(parent, false);
            labelObject.transform.localPosition = localPosition;
            var label = labelObject.AddComponent<TextMesh>();
            label.text = text;
            label.fontSize = 48;
            label.characterSize = size;
            label.anchor = anchor;
            label.alignment = TextAlignment.Center;
            label.color = color;
            return label;
        }

        private void UpdateVisualState()
        {
            for (var i = 0; i < choiceVisuals.Count; i++)
            {
                var visual = choiceVisuals[i];
                var active = i == activeChoiceIndex;
                if (visual.root != null)
                {
                    visual.root.localScale = Vector3.one * (active ? 1.16f : 0.92f);
                }

                if (visual.orbitArc != null)
                {
                    visual.orbitArc.widthMultiplier = active ? 0.28f : 0.12f;
                }
            }

            if (reviewPauseLabel != null && Loaded)
            {
                var choice = document.choices[Mathf.Clamp(activeChoiceIndex, 0, document.choices.Length - 1)];
                reviewPauseLabel.text = "MATCH LOOP V3\n" +
                                        "choice " + (activeChoiceIndex + 1) + "/" + document.choices.Length + " / " + Safe(choice.title) + "\n" +
                                        "proposal-only / review paused";
            }
        }

        private void BillboardLabels()
        {
            var camera = Camera.main;
            if (camera == null)
            {
                return;
            }

            for (var i = 0; i < choiceVisuals.Count; i++)
            {
                Billboard(choiceVisuals[i].titleLabel, camera);
                Billboard(choiceVisuals[i].feedbackLabel, camera);
            }

            Billboard(reviewPauseLabel, camera);
        }

        private static void Billboard(TextMesh label, Camera camera)
        {
            if (label == null)
            {
                return;
            }

            label.transform.rotation = Quaternion.LookRotation(label.transform.position - camera.transform.position);
        }

        private void ClearExistingSurface()
        {
            var oldSurfaceRoot = surfaceRoot;
            surfaceRoot = null;
            if (oldSurfaceRoot != null)
            {
                if (Application.isPlaying)
                {
                    Destroy(oldSurfaceRoot.gameObject);
                }
                else
                {
                    DestroyImmediate(oldSurfaceRoot.gameObject);
                }
            }

            var parent = visualRootParent != null ? visualRootParent : transform;
            var existing = parent.Find(SurfaceRootName);
            if (existing != null && existing != oldSurfaceRoot)
            {
                if (Application.isPlaying)
                {
                    Destroy(existing.gameObject);
                }
                else
                {
                    DestroyImmediate(existing.gameObject);
                }
            }

            choiceVisuals.Clear();
        }

        private static Material CreateMaterial(string materialName, Color color, Color emission)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }

            var material = new Material(shader)
            {
                name = materialName
            };

            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", color);
            }
            else if (material.HasProperty("_Color"))
            {
                material.SetColor("_Color", color);
            }

            if (material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", emission);
            }

            return material;
        }

        private static Color ParseColor(string hex, Color fallback)
        {
            if (!string.IsNullOrWhiteSpace(hex) && ColorUtility.TryParseHtmlString(hex, out var color))
            {
                return color;
            }

            return fallback;
        }

        private static void Normalize(PlayableMatchLoopV3Document doc)
        {
            if (doc == null)
            {
                return;
            }

            doc.safety ??= new PlayableMatchLoopV3Safety();
            doc.summary ??= new PlayableMatchLoopV3Summary();
            doc.choices ??= Array.Empty<PlayableMatchLoopV3Choice>();
            doc.unityRuntimeContract ??= new PlayableMatchLoopV3RuntimeContract();
            doc.acceptanceProof ??= new PlayableMatchLoopV3AcceptanceProof();

            for (var i = 0; i < doc.choices.Length; i++)
            {
                var choice = doc.choices[i] ?? new PlayableMatchLoopV3Choice();
                doc.choices[i] = choice;
                choice.sourceCardIds ??= Array.Empty<string>();
                choice.sourceCardLabels ??= Array.Empty<string>();
                choice.resourceDelta ??= new PlayableMatchLoopV3ResourceDelta();
                choice.visual ??= new PlayableMatchLoopV3Visual();
                choice.safety ??= new PlayableMatchLoopV3ChoiceSafety();
            }
        }

        private int CountActiveChoiceCards()
        {
            var count = 0;
            for (var i = 0; i < choiceVisuals.Count; i++)
            {
                if (choiceVisuals[i].card != null && choiceVisuals[i].card.gameObject.activeInHierarchy)
                {
                    count++;
                }
            }

            return count;
        }

        private int CountActiveResourceBars()
        {
            var count = 0;
            for (var i = 0; i < choiceVisuals.Count; i++)
            {
                var bars = choiceVisuals[i].resourceBars;
                for (var j = 0; j < bars.Count; j++)
                {
                    if (bars[j] != null && bars[j].gameObject.activeInHierarchy)
                    {
                        count++;
                    }
                }
            }

            return count;
        }

        private int CountActiveOrbitArcs()
        {
            var count = 0;
            for (var i = 0; i < choiceVisuals.Count; i++)
            {
                if (choiceVisuals[i].orbitArc != null && choiceVisuals[i].orbitArc.gameObject.activeInHierarchy)
                {
                    count++;
                }
            }

            return count;
        }

        private int CountChoicesWithCompleteFeedback()
        {
            var count = 0;
            for (var i = 0; i < choiceVisuals.Count; i++)
            {
                var visual = choiceVisuals[i];
                if (visual.card != null &&
                    visual.orbitArc != null &&
                    visual.resourceBars.Count >= ResourceNames.Length &&
                    visual.feedbackLabel != null)
                {
                    count++;
                }
            }

            return count;
        }

        private static string ShortChoiceLabel(PlayableMatchLoopV3Choice choice, int index)
        {
            var title = Safe(choice?.title);
            if (title.Length > 36)
            {
                title = title.Substring(0, 33) + "...";
            }

            return "CHOICE " + (index + 1) + "\n" + title;
        }

        private static string Safe(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "unknown" : value;
        }

        private static string Sanitize(string value, int fallbackIndex)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "choice_" + fallbackIndex;
            }

            var chars = value.ToCharArray();
            for (var i = 0; i < chars.Length; i++)
            {
                if (!char.IsLetterOrDigit(chars[i]))
                {
                    chars[i] = '_';
                }
            }

            return new string(chars);
        }

        private sealed class ChoiceVisualBinding
        {
            public Transform root;
            public Transform card;
            public TextMesh titleLabel;
            public TextMesh feedbackLabel;
            public List<Transform> resourceBars = new List<Transform>();
            public LineRenderer orbitArc;
        }
    }
}
