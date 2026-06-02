using System.Text;
using UnityEngine;

namespace HapaBlackHorizon.Runtime
{
    [DisallowMultipleComponent]
    public sealed class RepoStateHud : MonoBehaviour
    {
        private const float Margin = 16f;
        private const float SummaryWidth = 360f;
        private const float SummaryHeight = 318f;

        private readonly StringBuilder textBuilder = new StringBuilder(1024);
        private FleetManifest manifest;
        private NodeShipView selectedShip;
        private string manifestPath;
        private bool temporaryManifest;
        private GUIStyle panelStyle;
        private GUIStyle headerStyle;
        private GUIStyle bodyStyle;
        private GUIStyle mutedStyle;
        private GUIStyle warningStyle;

        public void SetManifest(FleetManifest newManifest, string loadedPath, bool isTemporary)
        {
            manifest = newManifest;
            manifestPath = loadedPath;
            temporaryManifest = isTemporary;
        }

        public void SetSelected(NodeShipView ship)
        {
            selectedShip = ship;
        }

        private void OnGUI()
        {
            EnsureStyles();

            var rect = ResolvePanelRect();
            GUILayout.BeginArea(rect, panelStyle);

            GUILayout.Label("HAPA BLACK HORIZON", headerStyle);
            GUILayout.Label("Fleet MVP: repo state -> ship class -> stats -> orbit", mutedStyle);

            if (temporaryManifest)
            {
                GUILayout.Label("TEMPORARY RED MANIFEST - replace with Blue compiler output", warningStyle);
            }

            GUILayout.Space(8f);
            DrawManifestSummary();
            GUILayout.Space(8f);
            DrawSelectedSummary();

            GUILayout.EndArea();
        }

        private static Rect ResolvePanelRect()
        {
            var maxWidth = Mathf.Max(1f, Screen.width - Margin * 2f);
            var maxHeight = Mathf.Max(1f, Screen.height - Margin * 2f);
            return new Rect(Margin, Margin, Mathf.Min(SummaryWidth, maxWidth), Mathf.Min(SummaryHeight, maxHeight));
        }

        private void DrawManifestSummary()
        {
            if (manifest == null)
            {
                GUILayout.Label("Manifest: not loaded", bodyStyle);
                return;
            }

            var count = manifest.nodes == null ? 0 : manifest.nodes.Length;
            GUILayout.Label("Manifest: " + count + " nodes", bodyStyle);
            GUILayout.Label("Schema: " + Safe(manifest.schemaVersion) + " | Compiler: " + Safe(manifest.compilerVersion), mutedStyle);
            GUILayout.Label("Source: " + Safe(manifestPath), mutedStyle);
            GUILayout.Label("Generated: " + Safe(manifest.generatedAt), mutedStyle);
        }

        private void DrawSelectedSummary()
        {
            if (selectedShip == null || selectedShip.Node == null)
            {
                GUILayout.Label("Selected: none", bodyStyle);
                GUILayout.Label("Controls: click, N/P cycle, F focus, R recenter, I/O interior, C node duty, T telemetry, Esc cancel.", mutedStyle);
                return;
            }

            var node = selectedShip.Node;
            GUILayout.Label("Selected: " + node.DisplayLabel, bodyStyle);
            GUILayout.Label(node.shipClass + " | " + node.status + " | " + node.rarity, mutedStyle);
            DrawRepoHealth(node.repoHealth);
            GUILayout.Label(BuildStats(node.stats), mutedStyle);
            GUILayout.Label("Rooms: " + Join(node.rooms), mutedStyle);
            GUILayout.Label("Duties: " + Join(node.duties), mutedStyle);
            GUILayout.Label("Boundary/gravity: fleet clamp + walkable deck gravity active.", mutedStyle);
        }

        private string BuildStats(FleetStats stats)
        {
            if (stats == null)
            {
                return "No stats supplied.";
            }

            textBuilder.Clear();
            textBuilder.Append("size ").Append(stats.size)
                .Append(" | mass ").Append(stats.mass)
                .Append(" | energy ").Append(stats.energy)
                .Append(" | armor ").Append(stats.armor)
                .Append('\n')
                .Append("sensors ").Append(stats.sensors)
                .Append(" | cargo ").Append(stats.cargo)
                .Append(" | thrust ").Append(stats.thrust)
                .Append(" | crew ").Append(stats.crewCapacity)
                .Append('\n')
                .Append("complexity ").Append(stats.complexity)
                .Append(" | alignment ").Append(stats.alignment);
            return textBuilder.ToString();
        }

        private void DrawRepoHealth(FleetRepoHealth health)
        {
            if (health == null || string.IsNullOrWhiteSpace(health.state))
            {
                GUILayout.Label("Repo health: not supplied by manifest", mutedStyle);
                return;
            }

            GUILayout.Label("Repo health: " + health.state +
                            " | severity " + health.severity +
                            " | dirty " + health.dirtyCount, mutedStyle);

            if (health.statusSample != null && health.statusSample.Length > 0)
            {
                GUILayout.Label("Status sample: " + health.statusSample[0], mutedStyle);
            }
        }

        private static string Join(string[] values)
        {
            return values == null || values.Length == 0 ? "None listed." : string.Join(", ", values);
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
                fontSize = 18,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(0.9f, 0.98f, 1f) },
                wordWrap = true
            };

            bodyStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 13,
                normal = { textColor = new Color(0.76f, 0.92f, 1f) },
                wordWrap = true
            };

            mutedStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 11,
                normal = { textColor = new Color(0.55f, 0.68f, 0.78f) },
                wordWrap = true
            };

            warningStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 11,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(1f, 0.66f, 0.16f) },
                wordWrap = true
            };
        }
    }
}
