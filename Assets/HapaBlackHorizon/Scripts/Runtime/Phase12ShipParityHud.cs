using UnityEngine;

namespace HapaBlackHorizon.Runtime
{
    [DisallowMultipleComponent]
    public sealed class Phase12ShipParityHud : MonoBehaviour
    {
        public const string PresenterTitle = "SHIP PARITY // PHASE 12";

        private const float Margin = 16f;
        private const float PanelWidth = 430f;
        private const float PanelHeight = 370f;

        [SerializeField] private Phase12ShipParityLoader parityLoader;
        [SerializeField] private ShipSelectionController selectionController;
        [SerializeField] private bool showHud = true;
        [SerializeField] private string[] presenterNodeIds =
        {
            "hapa-dev-proto",
            "hapa-mlx-station",
            "hapa",
            "hapa-drama",
            "hapa-overwatch-kanban",
            "hapa-quest-keeper"
        };

        private Phase12ShipParityDocument parityDocument;
        private bool loadAttempted;
        private GUIStyle panelStyle;
        private GUIStyle headerStyle;
        private GUIStyle bodyStyle;
        private GUIStyle mutedStyle;
        private GUIStyle warningStyle;

        public void Configure(Phase12ShipParityLoader loader, ShipSelectionController selection)
        {
            parityLoader = loader != null ? loader : parityLoader;
            selectionController = selection != null ? selection : selectionController;
            loadAttempted = false;
            parityDocument = null;
            EnsureLoaded();
        }

        public string[] BuildPresenterRows(string[] nodeIds = null)
        {
            EnsureLoaded();
            if (parityDocument == null)
            {
                return new[] { "Phase 12 ship parity contract not loaded." };
            }

            var ids = nodeIds != null && nodeIds.Length > 0 ? nodeIds : presenterNodeIds;
            var rowCount = ids.Length;
            var rows = new string[rowCount];

            for (var i = 0; i < rowCount; i++)
            {
                var node = parityDocument.FindNode(ids[i]);
                rows[i] = BuildPresenterRow(node, ids[i]);
            }

            return rows;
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

            GUILayout.Label(PresenterTitle, headerStyle);

            if (parityDocument == null)
            {
                GUILayout.Label("Parity contract: not loaded", warningStyle);
                GUILayout.Label(Phase12ShipParityLoader.GeneratedParityPath, mutedStyle);
                GUILayout.EndArea();
                return;
            }

            DrawSummary();
            GUILayout.Space(8f);
            DrawSelectedNode();
            GUILayout.Space(8f);
            DrawPresenterRows();

            GUILayout.EndArea();
        }

        private void DrawSummary()
        {
            var summary = parityDocument.summary;
            GUILayout.Label(
                "Nodes " + summary.nodeCount +
                " | specified " + summary.functionallySpecifiedCount +
                " | runtime " + summary.runtimeShipCount +
                " | pending " + summary.unityRuntimePendingCount,
                bodyStyle);
            GUILayout.Label(
                "Systems " + summary.requiredSystemCount +
                " | full parity " + summary.fullParityVerifiedCount +
                " | avg score " + summary.averageParityScore,
                summary.fullParityVerifiedCount == 0 ? mutedStyle : warningStyle);
        }

        private void DrawSelectedNode()
        {
            var selected = selectionController != null ? selectionController.SelectedShip : null;
            var selectedId = selected?.Node != null ? selected.Node.id : presenterNodeIds[0];
            var parity = parityDocument.FindNode(selectedId);

            GUILayout.Label("Selected", bodyStyle);
            if (parity == null)
            {
                GUILayout.Label("No Phase 12 parity row for " + Safe(selectedId), warningStyle);
                return;
            }

            GUILayout.Label(BuildPresenterRow(parity, selectedId), mutedStyle);
            var unity = parity.FindSystem("unity_runtime");
            GUILayout.Label("Unity: " + Safe(unity?.status) + " | gap: " + First(parity.blockingGaps), mutedStyle);
        }

        private void DrawPresenterRows()
        {
            GUILayout.Label("Reference Rows", bodyStyle);
            var rows = BuildPresenterRows();
            for (var i = 0; i < rows.Length; i++)
            {
                GUILayout.Label(rows[i], mutedStyle);
            }
        }

        private void ResolveReferences()
        {
            if (parityLoader == null)
            {
                parityLoader = GetComponent<Phase12ShipParityLoader>();
            }

            if (parityLoader == null)
            {
                parityLoader = Object.FindAnyObjectByType<Phase12ShipParityLoader>();
            }

            if (selectionController == null)
            {
                selectionController = Object.FindAnyObjectByType<ShipSelectionController>();
            }
        }

        private void EnsureLoaded()
        {
            if (parityDocument != null || loadAttempted)
            {
                return;
            }

            ResolveReferences();
            loadAttempted = true;
            parityDocument = parityLoader != null ? parityLoader.LoadParity() : null;
        }

        private static string BuildPresenterRow(Phase12ShipParityNode node, string fallbackNodeId)
        {
            if (node == null)
            {
                return Safe(fallbackNodeId) + " | missing parity row";
            }

            var unity = node.FindSystem("unity_runtime");
            return Safe(node.nodeId) +
                   " | " + Safe(node.currentParityTier) +
                   " | score " + node.parityScore +
                   " | Unity " + Safe(unity?.status) +
                   " | gap " + First(node.blockingGaps);
        }

        private static Rect ResolvePanelRect()
        {
            var maxWidth = Mathf.Max(1f, Screen.width - Margin * 2f);
            var maxHeight = Mathf.Max(1f, Screen.height - Margin * 2f);
            var width = Mathf.Min(PanelWidth, maxWidth);
            var height = Mathf.Min(PanelHeight, maxHeight);
            return new Rect(Margin, Screen.height - height - Margin, width, height);
        }

        private static string First(string[] values)
        {
            if (values == null || values.Length == 0 || string.IsNullOrWhiteSpace(values[0]))
            {
                return "none";
            }

            return values[0];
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
                normal = { textColor = new Color(0.9f, 1f, 0.96f) },
                wordWrap = true
            };

            bodyStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 12,
                normal = { textColor = new Color(0.78f, 0.94f, 1f) },
                wordWrap = true
            };

            mutedStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 10,
                normal = { textColor = new Color(0.62f, 0.8f, 0.86f) },
                wordWrap = true
            };

            warningStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 11,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(1f, 0.72f, 0.42f) },
                wordWrap = true
            };
        }
    }
}
