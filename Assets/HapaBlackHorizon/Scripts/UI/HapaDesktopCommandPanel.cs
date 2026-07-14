using System;
using System.Collections.Generic;
using HapaBlackHorizon.Runtime;
using UnityEngine;

namespace HapaBlackHorizon.Interaction
{
    [DisallowMultipleComponent]
    public sealed class HapaDesktopCommandPanel : MonoBehaviour
    {
        private const string DesktopProvenance =
            "Desktop command panel command. Safe visual/runtime control only; no repository, service, scene, prefab, asset, credential, or authority mutation.";
        private const string LoreArchiveTargetId = "hapa-lore-node";
        private const string LoreArchiveTaskId = "bh9-ship-04-lore-interior-panels";
        private const string LoreArchiveSocketId = "node-control-lore-command";
        private const string AvatarFoundryTargetId = "hapa-avatar-node";
        private const string AvatarFoundryTaskId = "bh9-ship-05-avatar-interior-panels";
        private const string AvatarFoundrySocketId = "node-control-avatar-command";
        private const string AholoObservatoryTargetId = "hapa-aholo-viewer";
        private const string AholoObservatoryTaskId = "bh9-ship-06-aholo-interior-panels";
        private const string AholoObservatorySocketId = "node-control-aholo-command";

        [SerializeField] private bool visible = true;
        [SerializeField] private Rect panelRect = new Rect(16f, 16f, 340f, 600f);
        [SerializeField] private Color panelColor = new Color(0.018f, 0.026f, 0.038f, 0.9f);
        [SerializeField] private Color accentColor = new Color(0.38f, 0.94f, 1f);
        [SerializeField] private Color warmAccentColor = new Color(1f, 0.66f, 0.28f);

        [SerializeField] private HapaInputRouter inputRouter;
        [SerializeField] private HapaPhoneDeckBridge phoneDeckBridge;
        [SerializeField] private HapaWebSocketCommandBridge webSocketCommandBridge;
        [SerializeField] private HapaShipInteriorNavigator interiorNavigator;

        private GUIStyle panelStyle;
        private GUIStyle titleStyle;
        private GUIStyle sectionStyle;
        private GUIStyle bodyStyle;
        private GUIStyle mutedStyle;
        private GUIStyle statusOkStyle;
        private GUIStyle statusWarnStyle;
        private GUIStyle buttonStyle;
        private GUIStyle selectedButtonStyle;
        private Texture2D panelTexture;
        private Vector2 scrollPosition;
        private HapaInputRouter subscribedRouter;
        private HapaCommand lastCommand;
        private bool hasLastCommand;
        private float lastCommandAt;

        public bool Visible => visible;
        public string LastCommandSummary => hasLastCommand ? FormatCommandSummary(lastCommand) : "standby";
        public bool DesktopControlReady => inputRouter != null;
        public bool PhoneControlAvailable => webSocketCommandBridge != null && webSocketCommandBridge.IsConnected;

        private void OnEnable()
        {
            ResolveReferences();
            SubscribeToRouter();
        }

        private void OnDisable()
        {
            UnsubscribeFromRouter();
        }

        public void Configure(
            HapaInputRouter router,
            HapaPhoneDeckBridge phoneBridge,
            HapaWebSocketCommandBridge socketBridge,
            HapaShipInteriorNavigator navigator)
        {
            UnsubscribeFromRouter();
            inputRouter = router != null ? router : inputRouter;
            phoneDeckBridge = phoneBridge != null ? phoneBridge : phoneDeckBridge;
            webSocketCommandBridge = socketBridge != null ? socketBridge : webSocketCommandBridge;
            interiorNavigator = navigator != null ? navigator : interiorNavigator;
            ResolveReferences();
            SubscribeToRouter();
        }

        private void OnGUI()
        {
            if (!visible)
            {
                return;
            }

            EnsureStyles();
            ResolveReferences();
            SubscribeToRouter();

            if (interiorNavigator != null && interiorNavigator.IsInsideInterior)
            {
                DrawInteriorCompactPanel();
                return;
            }

            GUILayout.BeginArea(ResolvePanelRect(), panelStyle);
            scrollPosition = GUILayout.BeginScrollView(scrollPosition, false, true);
            DrawHeader();
            DrawShipSelector();
            DrawCoreControls();
            DrawInteriorControls();
            DrawBoardControls();
            DrawAuthorityControls();
            DrawLastCommand();
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }

        private Rect ResolvePanelRect()
        {
            var maxWidth = Mathf.Max(1f, Screen.width - 32f);
            var width = Mathf.Min(340f, Mathf.Max(300f, Mathf.Min(panelRect.width, maxWidth * 0.32f)));
            var maxHeight = Mathf.Max(1f, Screen.height - 32f);
            var height = Mathf.Min(600f, Mathf.Min(panelRect.height, maxHeight));
            return new Rect(16f, Mathf.Clamp(panelRect.y, 12f, Mathf.Max(12f, Screen.height - height - 12f)), width, height);
        }

        private Rect ResolveInteriorPanelRect()
        {
            var width = Mathf.Min(330f, Mathf.Max(280f, Screen.width - 32f));
            var hasNodePanelControls = IsQuestRelaySelected() || IsLoreArchiveSelected() || IsAvatarFoundrySelected() || IsAholoObservatorySelected();
            var height = hasNodePanelControls ? 388f : 178f;
            return new Rect(16f, 16f, width, height);
        }

        private void DrawInteriorCompactPanel()
        {
            GUILayout.BeginArea(ResolveInteriorPanelRect(), panelStyle);
            GUILayout.Label("Interior Flight Desk", titleStyle);
            GUILayout.Label(ResolveSelectedShip()?.Node?.DisplayLabel ?? "Walkable Interior", sectionStyle);
            DrawButtonRow(
                ("Exit", () => IssueCommand(HapaCommandType.ExitInterior)),
                ("Center", () => IssueInteriorPose(0f, 0f, 0f)));
            DrawButtonRow(
                ("Look L", () => IssueInteriorPose(-38f, 0f, 0f)),
                ("Look R", () => IssueInteriorPose(38f, 0f, 0f)));
            if (IsQuestRelaySelected())
            {
                DrawQuestTaskControls();
            }
            else if (IsLoreArchiveSelected())
            {
                DrawLoreBrowseControls();
            }
            else if (IsAvatarFoundrySelected())
            {
                DrawAvatarInspectControls();
            }
            else if (IsAholoObservatorySelected())
            {
                DrawAholoViewerControls();
            }

            GUILayout.Label("phone linked / desktop fallback ready", statusOkStyle);
            GUILayout.EndArea();
        }

        private void DrawHeader()
        {
            GUILayout.Label("Hapa Flight Desk", titleStyle);
            GUILayout.Space(4f);

            var selected = ResolveSelectedShip();
            GUILayout.Label(selected?.Node?.DisplayLabel ?? "No ship selected", sectionStyle);
            GUILayout.Label(Safe(selected?.Node?.id, "select a node"), mutedStyle);
            GUILayout.Space(6f);

            GUILayout.BeginHorizontal();
            GUILayout.Label("Desktop", statusOkStyle, GUILayout.Width(86f));
            GUILayout.Label(inputRouter != null ? "ready" : "missing router", inputRouter != null ? statusOkStyle : statusWarnStyle);
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            GUILayout.Label("Phone", webSocketCommandBridge != null && webSocketCommandBridge.IsConnected ? statusOkStyle : statusWarnStyle, GUILayout.Width(86f));
            GUILayout.Label(ResolveBridgeSummary(), webSocketCommandBridge != null && webSocketCommandBridge.IsConnected ? statusOkStyle : mutedStyle);
            GUILayout.EndHorizontal();
            GUILayout.Space(8f);
        }

        private void DrawShipSelector()
        {
            GUILayout.Label("Ships", sectionStyle);

            var ships = ResolveShips();
            if (ships.Count == 0)
            {
                GUILayout.Label("No live ships registered.", mutedStyle);
                GUILayout.Space(8f);
                return;
            }

            var selected = ResolveSelectedShip();
            for (var i = 0; i < ships.Count; i++)
            {
                var ship = ships[i];
                if (ship == null)
                {
                    continue;
                }

                var isSelected = ship == selected;
                if (GUILayout.Button(Compact(ship.Node?.DisplayLabel ?? ship.name, 38), isSelected ? selectedButtonStyle : buttonStyle, GUILayout.Height(32f)))
                {
                    IssueCommand(HapaCommandType.SelectShip, HapaInputRouter.ShipId(ship));
                }
            }

            GUILayout.Space(8f);
        }

        private void DrawCoreControls()
        {
            GUILayout.Label("Flight", sectionStyle);
            DrawButtonRow(
                ("Prev", () => IssueCommand(HapaCommandType.CycleShip, direction: -1)),
                ("Next", () => IssueCommand(HapaCommandType.CycleShip, direction: 1)));
            DrawButtonRow(
                ("Focus", () => IssueCommand(HapaCommandType.FocusSelectedShip)),
                ("Recenter", () => IssueCommand(HapaCommandType.Recenter)));
            DrawButtonRow(
                ("Duty", () => IssueCommand(HapaCommandType.PlayNodeDutyCard)),
                ("Pulse", () => IssueCommand(
                    HapaCommandType.PlaySafeDutyCard,
                    "hapa-overwatch-kanban",
                    "desktop-overwatch-pulse",
                    "node-control-kanban-command")));
            GUILayout.Space(8f);
        }

        private void DrawInteriorControls()
        {
            GUILayout.Label("Interior", sectionStyle);
            DrawButtonRow(
                ("Enter", () => IssueCommand(HapaCommandType.EnterInterior)),
                ("Exit", () => IssueCommand(HapaCommandType.ExitInterior)));
            DrawButtonRow(
                ("Look L", () => IssueInteriorPose(-38f, 0f, 0f)),
                ("Center", () => IssueInteriorPose(0f, 0f, 0f)),
                ("Look R", () => IssueInteriorPose(38f, 0f, 0f)));
            DrawButtonRow(
                ("Up", () => IssueInteriorPose(0f, -22f, 0f)),
                ("Down", () => IssueInteriorPose(0f, 20f, 0f)));

            var inside = interiorNavigator != null && interiorNavigator.IsInsideInterior;
            GUILayout.Label(inside ? "interior live" : "exterior view", inside ? statusOkStyle : mutedStyle);
            GUILayout.Space(8f);
        }

        private void DrawBoardControls()
        {
            GUILayout.Label("Board", sectionStyle);
            DrawButtonRow(
                ("Lane", () => IssueCommand(
                    HapaCommandType.ApplyOverwatchFilter,
                    "hapa-overwatch-kanban",
                    "board-lane-focus",
                    "node-control-kanban-command",
                    filterKind: "state",
                    filterValue: "in_progress")),
                ("Next Card", () => IssueCommand(
                    HapaCommandType.CycleOverwatchFilter,
                    "hapa-overwatch-kanban",
                    "board-selected-card",
                    "node-control-kanban-command",
                    direction: 1,
                    filterKind: "task")));
            DrawButtonRow(
                ("Prev Card", () => IssueCommand(
                    HapaCommandType.CycleOverwatchFilter,
                    "hapa-overwatch-kanban",
                    "board-selected-card",
                    "node-control-kanban-command",
                    direction: -1,
                    filterKind: "task")),
                ("Room", () => IssueInteriorPose(0f, 0f, 0f)));
            DrawButtonRow(
                ("Actor", () => IssueCommand(HapaCommandType.CycleOverwatchFilter, filterKind: "actor", direction: 1)),
                ("Type", () => IssueCommand(HapaCommandType.CycleOverwatchFilter, filterKind: "type", direction: 1)));
            DrawButtonRow(
                ("Task", () => IssueCommand(HapaCommandType.CycleOverwatchFilter, filterKind: "task", direction: 1)),
                ("State", () => IssueCommand(HapaCommandType.CycleOverwatchFilter, filterKind: "state", direction: 1)));
            DrawButtonRow(("Clear", () => IssueCommand(HapaCommandType.ClearOverwatchFilter)));
            GUILayout.Space(4f);
            GUILayout.Label("Quest Tasks", sectionStyle);
            DrawQuestTaskControls();
            GUILayout.Space(4f);
            GUILayout.Label("Lore Browse", sectionStyle);
            DrawLoreBrowseControls();
            GUILayout.Space(8f);
            GUILayout.Label("Avatar Inspect", sectionStyle);
            DrawAvatarInspectControls();
            GUILayout.Space(8f);
            GUILayout.Label("Aholo Viewer", sectionStyle);
            DrawAholoViewerControls();
            GUILayout.Space(8f);
        }

        private void DrawQuestTaskControls()
        {
            DrawButtonRow(
                ("Ready", () => IssueQuestTaskFilter("quest-ready-tasks", "backlog")),
                ("Blocked", () => IssueQuestTaskFilter("quest-blocker-rack", "blocked")));
            DrawButtonRow(
                ("Next Task", () => IssueQuestTaskCycle(1)),
                ("Prev Task", () => IssueQuestTaskCycle(-1)));
            DrawButtonRow(
                ("Clear", () => IssueQuestTaskClear()),
                ("Room", () => IssueInteriorPose(0f, 0f, 0f)));
        }

        private void DrawLoreBrowseControls()
        {
            DrawButtonRow(
                ("Timeline", () => IssueLoreBrowseFilter("lore-timeline-panel")),
                ("Provenance", () => IssueLoreBrowseFilter("lore-provenance-panel")));
            DrawButtonRow(
                ("Canon", () => IssueLoreBrowseFilter("lore-canon-vault-panel")),
                ("Sources", () => IssueLoreBrowseFilter("lore-source-review-panel")));
            DrawButtonRow(
                ("Next", () => IssueLoreBrowseCycle(1)),
                ("Prev", () => IssueLoreBrowseCycle(-1)));
            DrawButtonRow(
                ("Clear", () => IssueLoreBrowseClear()),
                ("Room", () => IssueInteriorPose(0f, 0f, 0f)));
        }

        private void DrawAvatarInspectControls()
        {
            DrawButtonRow(
                ("Identity", () => IssueAvatarInspectFilter("avatar-identity-status")),
                ("Rigs", () => IssueAvatarInspectFilter("avatar-rig-readiness")));
            DrawButtonRow(
                ("Crew", () => IssueAvatarInspectFilter("avatar-crew-stations")),
                ("Portrait", () => IssueAvatarInspectFilter("avatar-portrait-assets")));
            DrawButtonRow(
                ("Next", () => IssueAvatarInspectCycle(1)),
                ("Prev", () => IssueAvatarInspectCycle(-1)));
            DrawButtonRow(
                ("Clear", () => IssueAvatarInspectClear()),
                ("Room", () => IssueInteriorPose(0f, 0f, 0f)));
        }

        private void DrawAholoViewerControls()
        {
            DrawButtonRow(
                ("Source", () => IssueAholoViewerFilter("aholo-source-asset")),
                ("Viewer", () => IssueAholoViewerFilter("aholo-viewer-controls")));
            DrawButtonRow(
                ("LOD", () => IssueAholoViewerFilter("aholo-lod-status")),
                ("Publish", () => IssueAholoViewerFilter("aholo-publication-gate")));
            DrawButtonRow(
                ("Next", () => IssueAholoViewerCycle(1)),
                ("Prev", () => IssueAholoViewerCycle(-1)));
            DrawButtonRow(
                ("Clear", () => IssueAholoViewerClear()),
                ("Room", () => IssueInteriorPose(0f, 0f, 0f)));
        }

        private void DrawAuthorityControls()
        {
            GUILayout.Label("Authority", sectionStyle);
            DrawButtonRow(("Record", IssueAuthorityRecord));
            GUILayout.Space(8f);
        }

        private void DrawLastCommand()
        {
            GUILayout.Label("Last", sectionStyle);
            GUILayout.Label(hasLastCommand ? FormatCommandSummary(lastCommand) : "standby", bodyStyle);
            if (hasLastCommand)
            {
                GUILayout.Label($"{TimeSpan.FromSeconds(Mathf.Max(0f, Time.unscaledTime - lastCommandAt)):mm\\:ss} ago", mutedStyle);
            }
        }

        private void DrawButtonRow(params (string label, Action action)[] buttons)
        {
            GUILayout.BeginHorizontal();
            for (var i = 0; i < buttons.Length; i++)
            {
                if (GUILayout.Button(buttons[i].label, buttonStyle, GUILayout.Height(34f)))
                {
                    buttons[i].action?.Invoke();
                }
            }
            GUILayout.EndHorizontal();
        }

        private void IssueCommand(
            HapaCommandType type,
            string targetId = "",
            string cardId = "",
            string socketId = "",
            int direction = 0,
            string filterKind = "",
            string filterValue = "")
        {
            ResolveReferences();
            if (inputRouter == null)
            {
                return;
            }

            var target = string.IsNullOrWhiteSpace(targetId) ? HapaInputRouter.ShipId(ResolveSelectedShip()) : targetId;
            inputRouter.Execute(HapaCommand.Create(
                type,
                HapaCommandSource.UI,
                target,
                cardId,
                socketId,
                direction,
                DesktopProvenance,
                filterKind,
                filterValue));
        }

        private void IssueInteriorPose(float yaw, float pitch, float roll)
        {
            ResolveReferences();
            if (inputRouter == null)
            {
                return;
            }

            var command = HapaCommand.Create(
                HapaCommandType.SetInteriorCameraPose,
                HapaCommandSource.UI,
                HapaInputRouter.ShipId(ResolveSelectedShip()),
                provenance: DesktopProvenance,
                orientationMode: "desktop-panel",
                controlIntent: "desktop-interior-camera",
                motionSource: "desktop-panel",
                motionPermission: "local-ui",
                motionSensorActive: false,
                motionYaw: yaw,
                motionPitch: pitch,
                motionRoll: roll,
                motionPrivacy: "desktop visual-control fallback only");
            inputRouter.Execute(command);
        }

        private void IssueQuestTaskFilter(string cardId, string stateFilter)
        {
            IssueCommand(
                HapaCommandType.ApplyOverwatchFilter,
                "hapa-open-tasks-node",
                cardId,
                "node-control-open-tasks-command",
                filterKind: "state",
                filterValue: stateFilter);
        }

        private void IssueQuestTaskCycle(int direction)
        {
            IssueCommand(
                HapaCommandType.CycleOverwatchFilter,
                "hapa-open-tasks-node",
                "quest-selected-task",
                "node-control-open-tasks-command",
                direction: direction,
                filterKind: "task");
        }

        private void IssueQuestTaskClear()
        {
            IssueCommand(
                HapaCommandType.ClearOverwatchFilter,
                "hapa-open-tasks-node",
                "quest-ready-tasks",
                "node-control-open-tasks-command");
        }

        private void IssueLoreBrowseFilter(string cardId)
        {
            IssueCommand(
                HapaCommandType.ApplyOverwatchFilter,
                LoreArchiveTargetId,
                cardId,
                LoreArchiveSocketId,
                filterKind: "task",
                filterValue: LoreArchiveTaskId);
        }

        private void IssueLoreBrowseCycle(int direction)
        {
            IssueCommand(
                HapaCommandType.CycleOverwatchFilter,
                LoreArchiveTargetId,
                "lore-selected-panel",
                LoreArchiveSocketId,
                direction: direction,
                filterKind: "task",
                filterValue: LoreArchiveTaskId);
        }

        private void IssueLoreBrowseClear()
        {
            IssueCommand(
                HapaCommandType.ClearOverwatchFilter,
                LoreArchiveTargetId,
                "lore-reading-room",
                LoreArchiveSocketId);
        }

        private void IssueAvatarInspectFilter(string cardId)
        {
            IssueCommand(
                HapaCommandType.ApplyOverwatchFilter,
                AvatarFoundryTargetId,
                cardId,
                AvatarFoundrySocketId,
                filterKind: "task",
                filterValue: AvatarFoundryTaskId);
        }

        private void IssueAvatarInspectCycle(int direction)
        {
            IssueCommand(
                HapaCommandType.CycleOverwatchFilter,
                AvatarFoundryTargetId,
                "avatar-selected-panel",
                AvatarFoundrySocketId,
                direction: direction,
                filterKind: "task",
                filterValue: AvatarFoundryTaskId);
        }

        private void IssueAvatarInspectClear()
        {
            IssueCommand(
                HapaCommandType.ClearOverwatchFilter,
                AvatarFoundryTargetId,
                "avatar-foundry-room",
                AvatarFoundrySocketId);
        }

        private void IssueAholoViewerFilter(string cardId)
        {
            IssueCommand(
                HapaCommandType.ApplyOverwatchFilter,
                AholoObservatoryTargetId,
                cardId,
                AholoObservatorySocketId,
                filterKind: "task",
                filterValue: AholoObservatoryTaskId);
        }

        private void IssueAholoViewerCycle(int direction)
        {
            IssueCommand(
                HapaCommandType.CycleOverwatchFilter,
                AholoObservatoryTargetId,
                "aholo-selected-panel",
                AholoObservatorySocketId,
                direction: direction,
                filterKind: "task",
                filterValue: AholoObservatoryTaskId);
        }

        private void IssueAholoViewerClear()
        {
            IssueCommand(
                HapaCommandType.ClearOverwatchFilter,
                AholoObservatoryTargetId,
                "aholo-observatory-room",
                AholoObservatorySocketId);
        }

        private bool IsQuestRelaySelected()
        {
            var nodeId = ResolveSelectedShip()?.Node?.id ?? string.Empty;
            return string.Equals(nodeId, "hapa-open-tasks-node", StringComparison.OrdinalIgnoreCase);
        }

        private bool IsLoreArchiveSelected()
        {
            var nodeId = ResolveSelectedShip()?.Node?.id ?? string.Empty;
            return string.Equals(nodeId, LoreArchiveTargetId, StringComparison.OrdinalIgnoreCase);
        }

        private bool IsAvatarFoundrySelected()
        {
            var nodeId = ResolveSelectedShip()?.Node?.id ?? string.Empty;
            return string.Equals(nodeId, AvatarFoundryTargetId, StringComparison.OrdinalIgnoreCase);
        }

        private bool IsAholoObservatorySelected()
        {
            var nodeId = ResolveSelectedShip()?.Node?.id ?? string.Empty;
            return string.Equals(nodeId, AholoObservatoryTargetId, StringComparison.OrdinalIgnoreCase);
        }

        private void IssueAuthorityRecord()
        {
            ResolveReferences();
            if (inputRouter == null)
            {
                return;
            }

            inputRouter.Execute(HapaCommand.Create(
                HapaCommandType.RequestAuthorizedAction,
                HapaCommandSource.UI,
                HapaInputRouter.ShipId(ResolveSelectedShip()),
                provenance: DesktopProvenance,
                operationId: "unity_scene_write_request",
                authorityGrantId: "desktop-local-fallback",
                confirmationState: "confirmed",
                authorityResult: "request_recorded_no_scene_mutation",
                redactedProvenance: "Desktop parity authority record; no raw secrets or mutation authority."));
        }

        private List<NodeShipView> ResolveShips()
        {
            ResolveReferences();
            if (inputRouter == null)
            {
                return new List<NodeShipView>();
            }

            if (inputRouter.Ships.Count == 0)
            {
                inputRouter.RefreshShipsFromScene();
            }

            var result = new List<NodeShipView>();
            for (var i = 0; i < inputRouter.Ships.Count; i++)
            {
                if (inputRouter.Ships[i] != null)
                {
                    result.Add(inputRouter.Ships[i]);
                }
            }

            return result;
        }

        private NodeShipView ResolveSelectedShip()
        {
            ResolveReferences();
            if (inputRouter != null && inputRouter.SelectedShip != null)
            {
                return inputRouter.SelectedShip;
            }

            var selector = FindAnyObjectByType<ShipSelectionController>();
            return selector != null ? selector.SelectedShip : null;
        }

        private string ResolveBridgeSummary()
        {
            if (webSocketCommandBridge != null && webSocketCommandBridge.IsConnected)
            {
                return "linked";
            }

            if (phoneDeckBridge != null && !string.IsNullOrWhiteSpace(phoneDeckBridge.LastStatusSummary))
            {
                return phoneDeckBridge.LastStatusSummary;
            }

            return "not connected";
        }

        private void ResolveReferences()
        {
            inputRouter ??= FindAnyObjectByType<HapaInputRouter>();
            phoneDeckBridge ??= FindAnyObjectByType<HapaPhoneDeckBridge>();
            webSocketCommandBridge ??= FindAnyObjectByType<HapaWebSocketCommandBridge>();
            interiorNavigator ??= FindAnyObjectByType<HapaShipInteriorNavigator>();
        }

        private void SubscribeToRouter()
        {
            if (inputRouter == null || subscribedRouter == inputRouter)
            {
                return;
            }

            UnsubscribeFromRouter();
            inputRouter.CommandIssued += HandleCommandIssued;
            subscribedRouter = inputRouter;
        }

        private void UnsubscribeFromRouter()
        {
            if (subscribedRouter == null)
            {
                return;
            }

            subscribedRouter.CommandIssued -= HandleCommandIssued;
            subscribedRouter = null;
        }

        private void HandleCommandIssued(HapaCommand command)
        {
            lastCommand = command;
            hasLastCommand = true;
            lastCommandAt = Time.unscaledTime;
        }

        private static string FormatCommandSummary(HapaCommand command)
        {
            var target = string.IsNullOrWhiteSpace(command.targetId) ? "selected" : command.targetId;
            return $"{command.type} -> {target} / {command.source}";
        }

        private static string Safe(string value, string fallback)
        {
            return string.IsNullOrWhiteSpace(value) ? fallback : value;
        }

        private static string Compact(string value, int maxLength)
        {
            var safeValue = string.IsNullOrWhiteSpace(value) ? "unknown" : value.Trim();
            var limit = Mathf.Max(4, maxLength);
            return safeValue.Length <= limit ? safeValue : safeValue.Substring(0, limit - 3) + "...";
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

            titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 22,
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white },
                wordWrap = true
            };

            sectionStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 15,
                fontStyle = FontStyle.Bold,
                normal = { textColor = accentColor },
                wordWrap = true
            };

            bodyStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 13,
                normal = { textColor = new Color(0.78f, 0.9f, 0.95f) },
                wordWrap = true
            };

            mutedStyle = new GUIStyle(bodyStyle)
            {
                normal = { textColor = new Color(0.58f, 0.7f, 0.76f) }
            };

            statusOkStyle = new GUIStyle(bodyStyle)
            {
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(0.42f, 1f, 0.68f) }
            };

            statusWarnStyle = new GUIStyle(bodyStyle)
            {
                fontStyle = FontStyle.Bold,
                normal = { textColor = warmAccentColor }
            };

            buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 12,
                fixedHeight = 0f,
                wordWrap = false,
                clipping = TextClipping.Clip
            };

            selectedButtonStyle = new GUIStyle(buttonStyle)
            {
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(0.55f, 1f, 0.72f) }
            };
        }
    }
}
