using HapaBlackHorizon.Runtime;
using UnityEngine;

namespace HapaBlackHorizon.Interaction
{
    [DisallowMultipleComponent]
    public sealed class NodeCardPanel : MonoBehaviour
    {
        private readonly System.Text.StringBuilder builder = new System.Text.StringBuilder(1024);

        [SerializeField] private bool visible = true;
        [SerializeField] private Rect panelRect = new Rect(0f, 16f, 380f, 480f);
        [SerializeField] private Color panelColor = new Color(0.025f, 0.04f, 0.06f, 0.88f);
        [SerializeField] private Color accentColor = new Color(0.28f, 1f, 0.68f);

        private NodeShipView selectedShip;
        private GUIStyle panelStyle;
        private GUIStyle headerStyle;
        private GUIStyle bodyStyle;
        private GUIStyle mutedStyle;
        private Texture2D panelTexture;
        private Vector2 scrollPosition;

        public bool HasReadableStatProfileDetail => selectedShip?.Node != null && HasReadableStatProfile(selectedShip.Node.statProfile);

        public string CurrentStatProfileDetail => selectedShip?.Node == null
            ? string.Empty
            : FormatStatProfileDetail(selectedShip.Node.statProfile);

        public void Show(NodeShipView ship)
        {
            selectedShip = ship;
            visible = true;
        }

        public void Hide()
        {
            visible = false;
        }

        public void Toggle()
        {
            visible = !visible;
        }

        private void OnGUI()
        {
            if (!visible || IsInteriorActive())
            {
                return;
            }

            EnsureStyles();
            GUILayout.BeginArea(ResolvePanelRect(), panelStyle);
            scrollPosition = GUILayout.BeginScrollView(scrollPosition, false, true);
            DrawSelectedShip();
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }

        private Rect ResolvePanelRect()
        {
            var maxWidth = Mathf.Max(1f, Screen.width - 32f);
            var maxHeight = Mathf.Max(1f, Screen.height - 32f);
            var width = Mathf.Min(panelRect.width, maxWidth);
            var height = Mathf.Min(panelRect.height, maxHeight);
            var x = Mathf.Max(16f, Screen.width - width - 16f);
            var y = Mathf.Clamp(panelRect.y, 16f, Mathf.Max(16f, Screen.height - height - 16f));
            return new Rect(x, y, width, height);
        }

        private void DrawSelectedShip()
        {
            if (selectedShip == null || selectedShip.Node == null)
            {
                GUILayout.Label("Node Card", headerStyle);
                GUILayout.Label("Select a ship to inspect manifest facts.", bodyStyle);
                GUILayout.Space(8f);
                GUILayout.Label("Runtime health: not checked in Unity.", mutedStyle);
                return;
            }

            var node = selectedShip.Node;
            GUILayout.Label(node.DisplayLabel, headerStyle);
            GUILayout.Label($"{Safe(node.shipClass)} / {Safe(node.nodeType)}", bodyStyle);
            GUILayout.Label($"{Safe(node.status)} / {Safe(node.rarity)}", mutedStyle);

            GUILayout.Space(8f);
            GUILayout.Label("Source", bodyStyle);
            GUILayout.Label($"Repo: {Safe(node.repoPath)}", mutedStyle);
            GUILayout.Label($"Branch: {Safe(node.branch)} / Commit: {Safe(node.commit)}", mutedStyle);

            GUILayout.Space(8f);
            GUILayout.Label("Stats", bodyStyle);
            GUILayout.Label(FormatStats(node.stats), mutedStyle);
            DrawStatProfileDetail(node.statProfile);

            GUILayout.Space(8f);
            GUILayout.Label("Rooms", bodyStyle);
            GUILayout.Label(Join(node.rooms), mutedStyle);

            GUILayout.Space(8f);
            GUILayout.Label("Duties", bodyStyle);
            GUILayout.Label(Join(node.duties), mutedStyle);

            GUILayout.Space(8f);
            DrawRuntimeState(selectedShip.RuntimeState);

            GUILayout.Space(8f);
            DrawOverwatchState(selectedShip.GetComponent<HapaNodeControlTelemetry>());

            GUILayout.Space(8f);
            GUILayout.Label("Controls", bodyStyle);
            GUILayout.Label("C pulses this node's control sockets. I enters the ship. O exits. T keeps the telemetry patrol proof path.", mutedStyle);

            GUILayout.Space(8f);
            GUILayout.Label("Provenance", bodyStyle);
            GUILayout.Label($"Node map: {Safe(node.provenance?.nodeMapRole)}", mutedStyle);
            GUILayout.Label($"Metrics: {Safe(node.provenance?.metricsSnapshotId)}", mutedStyle);
            GUILayout.Label("Runtime state is read-only and provenance-labeled; no repo or service mutation is available here.", mutedStyle);
        }

        private void DrawRuntimeState(NodeRuntimeStateEntry runtimeState)
        {
            GUILayout.Label("Runtime", bodyStyle);
            if (runtimeState?.liveState == null || string.IsNullOrWhiteSpace(runtimeState.liveState.overall))
            {
                GUILayout.Label("No runtime state loaded. Treat this as manifest/card data only.", mutedStyle);
                return;
            }

            var live = runtimeState.liveState;
            GUILayout.Label($"{Safe(live.overall)} / {Safe(live.truthStatus)} / {Safe(live.confidence)}", mutedStyle);
            GUILayout.Label(Safe(live.summary), mutedStyle);

            var refresh = runtimeState.refreshStatus;
            if (refresh != null && !string.IsNullOrWhiteSpace(refresh.freshness))
            {
                GUILayout.Label($"Refresh: {Safe(refresh.freshness)} / {Safe(refresh.commandSafety)} / next {ShortTimestamp(refresh.nextRefreshAfter)}", mutedStyle);
            }

            var duty = runtimeState.PrimaryDuty();
            if (duty != null)
            {
                GUILayout.Label($"Duty: {Safe(duty.label)} / {Safe(duty.status)} / {Safe(duty.commandSafety)}", mutedStyle);
            }

            var signal = runtimeState.PrimaryLiveSignal();
            if (signal != null)
            {
                GUILayout.Label($"Signal: {Safe(signal.kind)} / sev {signal.severity} / {Safe(signal.truthStatus)}", mutedStyle);
            }
        }

        private void DrawOverwatchState(HapaNodeControlTelemetry telemetry)
        {
            GUILayout.Label("Overwatch", bodyStyle);
            if (telemetry == null || telemetry.OverwatchEventCount == 0)
            {
                GUILayout.Label("No board events bound to this node panel.", mutedStyle);
                return;
            }

            GUILayout.Label($"{telemetry.FilteredOverwatchEventCount}/{telemetry.OverwatchEventCount} events / {telemetry.ActiveOverwatchFilterLabel}", mutedStyle);
            var primary = telemetry.PrimaryOverwatchEvent;
            if (primary == null)
            {
                GUILayout.Label("No event matches the active filter.", mutedStyle);
                return;
            }

            GUILayout.Label($"{Safe(primary.type)} / {Safe(primary.actor)} / {ShortTimestamp(primary.ts)}", mutedStyle);
            GUILayout.Label(Compact(primary.DisplayTitle(), 76), mutedStyle);
        }

        private void DrawStatProfileDetail(FleetStatProfile profile)
        {
            GUILayout.Space(4f);
            GUILayout.Label("Stat Profile", bodyStyle);
            GUILayout.Label(FormatStatProfileDetail(profile), mutedStyle);
        }

        private string FormatStats(FleetStats stats)
        {
            if (stats == null)
            {
                return "No stats supplied.";
            }

            builder.Clear();
            builder.Append("size ").Append(stats.size)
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
            return builder.ToString();
        }

        private string FormatStatProfileDetail(FleetStatProfile profile)
        {
            if (!HasReadableStatProfile(profile))
            {
                return "No stat profile audit supplied.";
            }

            builder.Clear();
            builder.Append("Profile: ").Append(Safe(profile.roleProfile))
                .Append(" / ").Append(Safe(profile.sourceSnapshotId))
                .Append(" / ").Append(Safe(profile.version));

            var focus = profile.focusStats;
            builder.Append('\n')
                .Append("Focus: mass ").Append(ValueOf(focus.mass))
                .Append(" | energy ").Append(ValueOf(focus.energy))
                .Append(" | armor ").Append(ValueOf(focus.armor))
                .Append(" | crew ").Append(ValueOf(focus.crewCapacity))
                .Append(" | duty ").Append(ValueOf(focus.dutyPressure));

            var signals = profile.signals;
            if (signals != null)
            {
                builder.Append('\n')
                    .Append("Signals: files ").Append(signals.fileCount)
                    .Append(" | deps ").Append(signals.dependencyCount)
                    .Append(" | scripts ").Append(signals.packageScriptCount)
                    .Append(" | tests ").Append(signals.testLikeFileCount)
                    .Append(" | rooms ").Append(signals.roomCount)
                    .Append(" | dirty ").Append(signals.dirtySeverity);
            }

            var thresholds = profile.thresholds;
            if (thresholds != null)
            {
                builder.Append('\n')
                    .Append("Thresholds: file ").Append(thresholds.fileScale)
                    .Append(" | package ").Append(thresholds.packageScale)
                    .Append(" | docs ").Append(thresholds.docsScale)
                    .Append(" | tests ").Append(thresholds.testScale)
                    .Append(" | source ").Append(thresholds.sourceScale);
            }

            AppendFocusBasis("mass", focus.mass);
            AppendFocusBasis("energy", focus.energy);
            AppendFocusBasis("armor", focus.armor);
            AppendFocusBasis("crew", focus.crewCapacity);
            AppendFocusBasis("duty", focus.dutyPressure);

            var provenance = profile.provenance != null && profile.provenance.Length > 0 ? profile.provenance[0] : null;
            builder.Append('\n')
                .Append("Truth: ")
                .Append(Safe(provenance?.classification))
                .Append(" / local deterministic projection; review-only.");

            return builder.ToString();
        }

        private void AppendFocusBasis(string label, FleetFocusStat focusStat)
        {
            if (focusStat == null || string.IsNullOrWhiteSpace(focusStat.basis))
            {
                return;
            }

            builder.Append('\n')
                .Append(label)
                .Append(": ")
                .Append(focusStat.value)
                .Append(" - ")
                .Append(Compact(focusStat.basis, 92));
        }

        private static int ValueOf(FleetFocusStat focusStat)
        {
            return focusStat == null ? 0 : focusStat.value;
        }

        private static bool HasReadableStatProfile(FleetStatProfile profile)
        {
            return profile != null &&
                   !string.IsNullOrWhiteSpace(profile.version) &&
                   !string.IsNullOrWhiteSpace(profile.sourceSnapshotId) &&
                   profile.focusStats?.mass != null &&
                   profile.focusStats.energy != null &&
                   profile.focusStats.armor != null &&
                   profile.focusStats.crewCapacity != null &&
                   profile.focusStats.dutyPressure != null &&
                   profile.provenance != null &&
                   profile.provenance.Length > 0;
        }

        private static string Join(string[] values)
        {
            return values == null || values.Length == 0 ? "None listed." : string.Join(", ", values);
        }

        private static string Safe(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "unknown" : value;
        }

        private static string Compact(string value, int maxLength)
        {
            var safeValue = Safe(value);
            var limit = Mathf.Max(4, maxLength);
            return safeValue.Length <= limit ? safeValue : safeValue.Substring(0, limit - 3) + "...";
        }

        private static string ShortTimestamp(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "time?";
            }

            return value.Length <= 16 ? value : value.Substring(5, 11);
        }

        private void EnsureStyles()
        {
            if (panelStyle != null)
            {
                return;
            }

            panelTexture = new Texture2D(1, 1, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave
            };
            panelTexture.SetPixel(0, 0, panelColor);
            panelTexture.Apply();

            panelStyle = new GUIStyle(GUI.skin.box)
            {
                padding = new RectOffset(14, 14, 12, 12),
                alignment = TextAnchor.UpperLeft,
                normal = { background = panelTexture }
            };

            headerStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18,
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white },
                wordWrap = true
            };

            bodyStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 13,
                fontStyle = FontStyle.Bold,
                normal = { textColor = accentColor },
                wordWrap = true
            };

            mutedStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 11,
                normal = { textColor = new Color(0.68f, 0.82f, 0.88f) },
                wordWrap = true
            };
        }

        private static bool IsInteriorActive()
        {
            var navigator = Object.FindAnyObjectByType<HapaShipInteriorNavigator>();
            return navigator != null && navigator.IsInsideInterior;
        }
    }
}
