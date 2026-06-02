using UnityEngine;

namespace HapaBlackHorizon.Runtime
{
    [DisallowMultipleComponent]
    public sealed class UnityDataHubOperatorHud : MonoBehaviour
    {
        private const float Margin = 16f;
        private const float PanelWidth = 410f;
        private const float PanelHeight = 462f;

        [SerializeField] private UnityGeneratedDataHubLoader dataHubLoader;
        [SerializeField] private ShipSelectionController selectionController;
        [SerializeField] private bool showHud = true;

        private UnityGeneratedDataHubDocument dataHub;
        private bool loadAttempted;
        private GUIStyle panelStyle;
        private GUIStyle headerStyle;
        private GUIStyle bodyStyle;
        private GUIStyle mutedStyle;
        private GUIStyle warningStyle;
        private GUIStyle chipStyle;

        public void Configure(UnityGeneratedDataHubLoader loader, ShipSelectionController selection)
        {
            dataHubLoader = loader != null ? loader : dataHubLoader;
            selectionController = selection != null ? selection : selectionController;
            loadAttempted = false;
            dataHub = null;
            EnsureLoaded();
        }

        private void Awake()
        {
            ResolveReferences();
        }

        private void OnGUI()
        {
            if (!showHud)
            {
                return;
            }

            EnsureStyles();
            EnsureLoaded();

            var rect = ResolvePanelRect();
            GUILayout.BeginArea(rect, panelStyle);

            GUILayout.Label("DATA HUB // OPERATOR", headerStyle);
            GUILayout.Label("Generated truth lanes, review pressure, authority posture, selected node.", mutedStyle);
            GUILayout.Space(6f);

            if (dataHub == null)
            {
                GUILayout.Label("Generated data hub: not loaded", warningStyle);
                GUILayout.Label("Expected Assets/HapaBlackHorizon/Data/Generated/unity_generated_data_hub.json", mutedStyle);
                GUILayout.EndArea();
                return;
            }

            DrawHubSummary();
            GUILayout.Space(8f);
            DrawTruthLanes();
            GUILayout.Space(8f);
            DrawReviewPressure();
            GUILayout.Space(8f);
            DrawAuthorityPosture();
            GUILayout.Space(8f);
            DrawSelectedNode();

            GUILayout.EndArea();
        }

        private void ResolveReferences()
        {
            if (dataHubLoader == null)
            {
                dataHubLoader = GetComponent<UnityGeneratedDataHubLoader>();
            }

            if (dataHubLoader == null)
            {
                dataHubLoader = Object.FindAnyObjectByType<UnityGeneratedDataHubLoader>();
            }

            if (selectionController == null)
            {
                selectionController = Object.FindAnyObjectByType<ShipSelectionController>();
            }
        }

        private void EnsureLoaded()
        {
            if (dataHub != null || loadAttempted)
            {
                return;
            }

            ResolveReferences();
            loadAttempted = true;
            dataHub = dataHubLoader != null ? dataHubLoader.LoadDataHub() : null;
        }

        private static Rect ResolvePanelRect()
        {
            var maxWidth = Mathf.Max(1f, Screen.width - Margin * 2f);
            var maxHeight = Mathf.Max(1f, Screen.height - Margin * 2f);
            var width = Mathf.Min(PanelWidth, maxWidth);
            var height = Mathf.Min(PanelHeight, maxHeight);
            return new Rect(Screen.width - width - Margin, Margin, width, height);
        }

        private void DrawHubSummary()
        {
            var summary = dataHub.summary;
            GUILayout.Label(
                "Hub: " + Safe(dataHub.hubId) +
                " | artifacts " + summary.artifactCount +
                " | Unity copies " + summary.unityCopiedArtifactCount,
                bodyStyle);
            GUILayout.Label(
                "Integrity: missing " + summary.missingSourceCount +
                " | mismatched " + summary.mismatchedUnityCopyCount +
                " | blocked " + summary.blockedItemCount +
                " | ready " + summary.operatorReady,
                summary.operatorReady ? mutedStyle : warningStyle);
            GUILayout.Label("Source: " + Safe(dataHubLoader?.LoadedDataHubPath), mutedStyle);
        }

        private void DrawTruthLanes()
        {
            GUILayout.Label("Truth Lanes", bodyStyle);
            DrawLaneChip("Runtime", "verified_runtime", new Color(0.37f, 0.95f, 0.78f));
            DrawLaneChip("Proposal", "generated_proposal", new Color(0.75f, 0.38f, 1f));
            DrawLaneChip("Lore", "lore_frame", new Color(0.95f, 0.76f, 0.31f));
            DrawLaneChip("Authority", "future_authority", new Color(1f, 0.54f, 0.3f));
            DrawLaneChip("Blocked", "blocked", new Color(1f, 0.37f, 0.48f));
        }

        private void DrawLaneChip(string label, string truthLane, Color color)
        {
            var previousColor = GUI.color;
            GUI.color = color;
            GUILayout.BeginHorizontal(chipStyle);
            GUI.color = previousColor;
            GUILayout.Label(label, bodyStyle, GUILayout.Width(86f));
            GUILayout.Label(dataHub.CountTruthLane(truthLane).ToString(), bodyStyle, GUILayout.Width(34f));
            GUILayout.Label(truthLane, mutedStyle);
            GUILayout.EndHorizontal();
        }

        private void DrawReviewPressure()
        {
            var telemetry = dataHub.FindArtifact("operator_telemetry_dashboard_v1");
            var demoRoute = dataHub.FindArtifact("phase4_operator_demo_capture_v1");

            GUILayout.Label("Review / Demo Pressure", bodyStyle);
            if (telemetry == null)
            {
                GUILayout.Label("Operator telemetry artifact not indexed.", warningStyle);
            }
            else
            {
                GUILayout.Label(
                    "Board events " + telemetry.summary.events +
                    " | review " + telemetry.summary.review +
                    " | nodes " + telemetry.summary.nodes +
                    " | phone " + telemetry.summary.phoneLinked,
                    mutedStyle);
            }

            if (demoRoute != null)
            {
                GUILayout.Label(
                    "Capture route: beats " + demoRoute.summary.beats +
                    " | required " + demoRoute.summary.required +
                    " | checklist " + demoRoute.summary.checklist +
                    " | forbidden " + demoRoute.summary.forbiddenClaims,
                    mutedStyle);
            }
        }

        private void DrawAuthorityPosture()
        {
            var ledger = dataHub.FindArtifact("phase4b_authority_operation_ledger");
            var safety = dataHub.safety;
            var mutationOpen = safety.repoMutationEnabled ||
                               safety.serviceExecutionEnabled ||
                               safety.credentialAccessEnabled ||
                               safety.prefabWritesEnabled ||
                               safety.persistentSceneMutationEnabled ||
                               safety.generatedAssetPromotionEnabled;

            GUILayout.Label("Authority Gates", bodyStyle);
            GUILayout.Label(
                "Mutation channels: " + (mutationOpen ? "open" : "closed in data hub") +
                " | generated-data copy only " + safety.unityGeneratedDataCopyOnly,
                mutationOpen ? warningStyle : mutedStyle);

            if (ledger != null)
            {
                GUILayout.Label(
                    "Ledger: ops " + ledger.summary.operations +
                    " | dry-run " + ledger.summary.dryRun +
                    " | target classes " + ledger.summary.targetClasses +
                    " | secrets " + ledger.summary.secrets +
                    " | live calls " + ledger.summary.liveCalls,
                    mutedStyle);
            }
        }

        private void DrawSelectedNode()
        {
            var selected = selectionController != null ? selectionController.SelectedShip : null;
            GUILayout.Label("Selected Node", bodyStyle);

            if (selected == null || selected.Node == null)
            {
                GUILayout.Label("None selected. Click a ship or use Tab to cycle.", mutedStyle);
                return;
            }

            var node = selected.Node;
            GUILayout.Label(node.DisplayLabel + " | " + Safe(node.shipClass) + " | " + Safe(node.rarity), bodyStyle);

            var liveState = selected.RuntimeState?.liveState;
            if (liveState != null)
            {
                GUILayout.Label("Live: " + Safe(liveState.overall) + " | " + Safe(liveState.summary), mutedStyle);
            }
            else
            {
                GUILayout.Label("Live: no runtime state bound", warningStyle);
            }
        }

        private static string Safe(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "unknown" : value;
        }

        private void EnsureStyles()
        {
            if (panelStyle != null)
            {
                return;
            }

            panelStyle = new GUIStyle(GUI.skin.box)
            {
                padding = new RectOffset(14, 14, 12, 12),
                alignment = TextAnchor.UpperLeft
            };

            headerStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 17,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(0.9f, 0.98f, 1f) },
                wordWrap = true
            };

            bodyStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 12,
                normal = { textColor = new Color(0.76f, 0.92f, 1f) },
                wordWrap = true
            };

            mutedStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 10,
                normal = { textColor = new Color(0.56f, 0.69f, 0.78f) },
                wordWrap = true
            };

            warningStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 10,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(1f, 0.66f, 0.16f) },
                wordWrap = true
            };

            chipStyle = new GUIStyle(GUI.skin.box)
            {
                padding = new RectOffset(7, 7, 3, 3),
                margin = new RectOffset(0, 0, 2, 2)
            };
        }
    }
}
