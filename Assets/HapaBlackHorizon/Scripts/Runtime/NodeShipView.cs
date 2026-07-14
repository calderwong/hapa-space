using UnityEngine;

namespace HapaBlackHorizon.Runtime
{
    [DisallowMultipleComponent]
    public sealed class NodeShipView : MonoBehaviour
    {
        private const string VisualRootName = "_GeneratedShipVisual";
        private const string LabelName = "_NodeLabel";
        private const string SelectionRingName = "_SelectionRing";
        private const string FocusAnchorName = "BH_GreenFocusAnchor";
        private const string InteriorRootName = "_WalkableInterior";
        private const float NodeLabelCharacterSize = 0.022f;

        [SerializeField] private string defaultShipClass = "Sensor Picket";
        [SerializeField] private Material bodyMaterial;
        [SerializeField] private Material accentMaterial;
        [SerializeField] private Material statusMaterial;

        private Transform visualRoot;
        private Transform labelRoot;
        private LineRenderer selectionRing;
        private TextMesh labelText;
        private bool selected;
        private bool worldLabelsSuppressed;
        private bool exteriorVisible = true;

        public FleetNode Node { get; private set; }
        public NodeRuntimeStateEntry RuntimeState { get; private set; }
        public Transform FocusAnchor { get; private set; }
        public Transform InteriorRoot { get; private set; }
        public Transform InteriorEntryAnchor { get; private set; }
        public bool HasWalkableInterior => InteriorRoot != null && InteriorEntryAnchor != null;

        public void Initialize(FleetNode node)
        {
            Node = node;
            defaultShipClass = string.IsNullOrWhiteSpace(node?.shipClass) ? defaultShipClass : node.shipClass;
            gameObject.name = "Ship_" + SanitizeName(node?.id ?? defaultShipClass);
            BuildVisuals();
        }

        public void SetRuntimeState(NodeRuntimeStateEntry runtimeState)
        {
            RuntimeState = runtimeState;
            RefreshLabel();
            SetSelected(selected);
        }

        public void SetSelected(bool isSelected)
        {
            selected = isSelected;
            if (selectionRing != null)
            {
                selectionRing.enabled = selected && exteriorVisible;
            }

            if (labelText != null)
            {
                labelText.color = selected ? Color.white : ResolveStatusColor(Node, RuntimeState);
            }
        }

        private void LateUpdate()
        {
            if (labelRoot == null || !labelRoot.gameObject.activeInHierarchy)
            {
                return;
            }

            var mainCamera = Camera.main;
            if (mainCamera == null)
            {
                return;
            }

            labelRoot.rotation = Quaternion.LookRotation(
                labelRoot.position - mainCamera.transform.position,
                mainCamera.transform.up);
        }

        private void BuildVisuals()
        {
            ClearGeneratedChildren();

            visualRoot = new GameObject(VisualRootName).transform;
            visualRoot.SetParent(transform, false);

            var palette = ResolvePalette(Node);
            var body = bodyMaterial != null ? bodyMaterial : CreateRuntimeMaterial("Ship Body", palette.body, 0.18f, 0.65f);
            var accent = accentMaterial != null ? accentMaterial : CreateRuntimeMaterial("Ship Accent", palette.accent, 0.05f, 0.25f);
            var status = statusMaterial != null ? statusMaterial : CreateRuntimeMaterial("Ship Status", palette.status, 0f, 0.15f);
            var dark = CreateRuntimeMaterial("Ship Dark", new Color(0.02f, 0.025f, 0.035f), 0.3f, 0.8f);

            var kitExteriorBuilt = HapaShipKitScaffold.TryBuildExterior(visualRoot, Node, defaultShipClass);
            if (!kitExteriorBuilt)
            {
                switch (ClassKey(defaultShipClass))
                {
                    case "sensorpicket":
                        BuildSensorPicket(body, accent, status, dark);
                        break;
                    case "forgecruiser":
                        BuildForgeCruiser(body, accent, status, dark);
                        break;
                    case "archiveark":
                        BuildArchiveArk(body, accent, status, dark);
                        break;
                    case "keyfrigate":
                        BuildKeyFrigate(body, accent, status, dark);
                        break;
                    case "mediafoundry":
                        BuildMediaFoundry(body, accent, status, dark);
                        break;
                    case "coordinatorrelay":
                        BuildCoordinatorRelay(body, accent, status, dark);
                        break;
                    default:
                        BuildUtilitySkiff(body, accent, status, dark);
                        break;
                }
            }

            HapaShipKitScaffold.TryBuildInterior(transform, Node, palette.status, out var interiorRoot, out var entryAnchor);
            InteriorRoot = interiorRoot;
            InteriorEntryAnchor = entryAnchor;

            CreateSelectionRing(palette.status);
            CreateLabel(palette.status);
            CreateFocusAnchor();
            ConfigureSelectionCollider();
            SetSelected(selected);
            SetExteriorVisible(exteriorVisible);
        }

        private void BuildSensorPicket(Material body, Material accent, Material status, Material dark)
        {
            CreatePart("slim hull", PrimitiveType.Cylinder, new Vector3(0f, 0f, 0f), new Vector3(0.55f, 2.4f, 0.55f), new Vector3(90f, 0f, 0f), body);
            CreatePart("forward sensor nose", PrimitiveType.Sphere, new Vector3(0f, 0f, 2.55f), new Vector3(0.7f, 0.7f, 0.7f), Vector3.zero, status);
            CreatePart("radar dish", PrimitiveType.Cylinder, new Vector3(0f, 0.9f, -0.35f), new Vector3(1.45f, 0.08f, 1.45f), Vector3.zero, accent);
            CreatePart("keel antenna", PrimitiveType.Cube, new Vector3(0f, -0.75f, -0.35f), new Vector3(0.12f, 1.5f, 0.12f), Vector3.zero, status);
            CreatePart("left fin", PrimitiveType.Cube, new Vector3(-0.78f, 0f, -0.9f), new Vector3(0.12f, 0.55f, 1.5f), Vector3.zero, dark);
            CreatePart("right fin", PrimitiveType.Cube, new Vector3(0.78f, 0f, -0.9f), new Vector3(0.12f, 0.55f, 1.5f), Vector3.zero, dark);
        }

        private void BuildForgeCruiser(Material body, Material accent, Material status, Material dark)
        {
            CreatePart("foundry hull", PrimitiveType.Cube, new Vector3(0f, 0f, 0f), new Vector3(2.8f, 0.8f, 4.2f), Vector3.zero, body);
            CreatePart("hot forge deck", PrimitiveType.Cube, new Vector3(0f, 0.65f, 0.25f), new Vector3(1.55f, 0.4f, 2.1f), Vector3.zero, accent);
            CreatePart("port armor slab", PrimitiveType.Cube, new Vector3(-1.9f, 0f, -0.2f), new Vector3(1.4f, 0.28f, 3.3f), new Vector3(0f, 0f, -8f), dark);
            CreatePart("starboard armor slab", PrimitiveType.Cube, new Vector3(1.9f, 0f, -0.2f), new Vector3(1.4f, 0.28f, 3.3f), new Vector3(0f, 0f, 8f), dark);
            CreatePart("left reactor", PrimitiveType.Cylinder, new Vector3(-0.78f, 0f, -2.45f), new Vector3(0.34f, 0.95f, 0.34f), new Vector3(90f, 0f, 0f), status);
            CreatePart("right reactor", PrimitiveType.Cylinder, new Vector3(0.78f, 0f, -2.45f), new Vector3(0.34f, 0.95f, 0.34f), new Vector3(90f, 0f, 0f), status);
        }

        private void BuildArchiveArk(Material body, Material accent, Material status, Material dark)
        {
            CreatePart("archive vault", PrimitiveType.Cube, new Vector3(0f, 0f, 0f), new Vector3(2.25f, 1.9f, 3.2f), Vector3.zero, body);
            CreatePart("memory spine", PrimitiveType.Cylinder, new Vector3(0f, 1.65f, 0f), new Vector3(0.32f, 1.45f, 0.32f), Vector3.zero, status);
            CreatePart("port archive pod", PrimitiveType.Cube, new Vector3(-1.85f, 0f, -0.35f), new Vector3(1f, 1.1f, 2.25f), Vector3.zero, dark);
            CreatePart("starboard archive pod", PrimitiveType.Cube, new Vector3(1.85f, 0f, -0.35f), new Vector3(1f, 1.1f, 2.25f), Vector3.zero, dark);
            CreatePart("truth beacon", PrimitiveType.Sphere, new Vector3(0f, 2.6f, 0f), new Vector3(0.62f, 0.62f, 0.62f), Vector3.zero, accent);
            CreatePart("keystone bow", PrimitiveType.Cube, new Vector3(0f, 0f, 2f), new Vector3(1.15f, 1.15f, 0.65f), new Vector3(0f, 45f, 0f), accent);
        }

        private void BuildKeyFrigate(Material body, Material accent, Material status, Material dark)
        {
            CreatePart("key lance", PrimitiveType.Cylinder, new Vector3(0f, 0f, 0.15f), new Vector3(0.38f, 3.2f, 0.38f), new Vector3(90f, 0f, 0f), body);
            CreatePart("forward key tooth", PrimitiveType.Cube, new Vector3(0.55f, 0f, 2.45f), new Vector3(0.45f, 0.45f, 0.75f), Vector3.zero, accent);
            CreatePart("key guard", PrimitiveType.Cube, new Vector3(0f, 0f, 0.8f), new Vector3(2.1f, 0.2f, 0.38f), Vector3.zero, status);
            CreatePart("encrypted core", PrimitiveType.Sphere, new Vector3(0f, 0f, -1.35f), new Vector3(1f, 1f, 1f), Vector3.zero, dark);
            CreatePart("left verifier fin", PrimitiveType.Cube, new Vector3(-0.85f, 0.35f, -0.95f), new Vector3(0.16f, 1.25f, 1.25f), new Vector3(0f, 0f, -18f), accent);
            CreatePart("right verifier fin", PrimitiveType.Cube, new Vector3(0.85f, 0.35f, -0.95f), new Vector3(0.16f, 1.25f, 1.25f), new Vector3(0f, 0f, 18f), accent);
        }

        private void BuildMediaFoundry(Material body, Material accent, Material status, Material dark)
        {
            CreatePart("studio spine", PrimitiveType.Cube, new Vector3(0f, 0f, 0f), new Vector3(1.7f, 0.7f, 4.1f), Vector3.zero, body);
            CreatePart("left render pod", PrimitiveType.Sphere, new Vector3(-1.45f, 0.15f, -0.45f), new Vector3(1.35f, 1.35f, 1.35f), Vector3.zero, accent);
            CreatePart("right render pod", PrimitiveType.Sphere, new Vector3(1.45f, 0.15f, -0.45f), new Vector3(1.35f, 1.35f, 1.35f), Vector3.zero, accent);
            CreatePart("front capture lens", PrimitiveType.Cylinder, new Vector3(0f, 0f, 2.35f), new Vector3(0.85f, 0.16f, 0.85f), new Vector3(90f, 0f, 0f), status);
            CreatePart("left waveform wing", PrimitiveType.Cube, new Vector3(-2.2f, 0f, 0.85f), new Vector3(1.15f, 0.18f, 1.9f), new Vector3(0f, 0f, -14f), dark);
            CreatePart("right waveform wing", PrimitiveType.Cube, new Vector3(2.2f, 0f, 0.85f), new Vector3(1.15f, 0.18f, 1.9f), new Vector3(0f, 0f, 14f), dark);
        }

        private void BuildCoordinatorRelay(Material body, Material accent, Material status, Material dark)
        {
            CreatePart("relay core", PrimitiveType.Sphere, new Vector3(0f, 0f, 0f), new Vector3(1.65f, 1.65f, 1.65f), Vector3.zero, body);
            CreatePart("north boom", PrimitiveType.Cube, new Vector3(0f, 0f, 2.05f), new Vector3(0.25f, 0.25f, 2.4f), Vector3.zero, accent);
            CreatePart("south boom", PrimitiveType.Cube, new Vector3(0f, 0f, -2.05f), new Vector3(0.25f, 0.25f, 2.4f), Vector3.zero, accent);
            CreatePart("west boom", PrimitiveType.Cube, new Vector3(-2.05f, 0f, 0f), new Vector3(2.4f, 0.25f, 0.25f), Vector3.zero, accent);
            CreatePart("east boom", PrimitiveType.Cube, new Vector3(2.05f, 0f, 0f), new Vector3(2.4f, 0.25f, 0.25f), Vector3.zero, accent);
            CreatePart("live signal eye", PrimitiveType.Sphere, new Vector3(0f, 1.2f, 0f), new Vector3(0.62f, 0.62f, 0.62f), Vector3.zero, status);
            CreatePart("shadow bus", PrimitiveType.Cylinder, new Vector3(0f, -0.95f, 0f), new Vector3(1.25f, 0.16f, 1.25f), Vector3.zero, dark);
        }

        private void BuildUtilitySkiff(Material body, Material accent, Material status, Material dark)
        {
            CreatePart("utility hull", PrimitiveType.Cube, new Vector3(0f, 0f, 0f), new Vector3(1.6f, 0.75f, 3f), Vector3.zero, body);
            CreatePart("cargo module", PrimitiveType.Cube, new Vector3(0f, 0.62f, -0.35f), new Vector3(1.2f, 0.55f, 1.4f), Vector3.zero, dark);
            CreatePart("status mast", PrimitiveType.Cylinder, new Vector3(0f, 1.25f, 0.65f), new Vector3(0.16f, 0.8f, 0.16f), Vector3.zero, status);
            CreatePart("left service wing", PrimitiveType.Cube, new Vector3(-1.25f, 0f, -0.45f), new Vector3(0.9f, 0.16f, 2.1f), Vector3.zero, accent);
            CreatePart("right service wing", PrimitiveType.Cube, new Vector3(1.25f, 0f, -0.45f), new Vector3(0.9f, 0.16f, 2.1f), Vector3.zero, accent);
        }

        private GameObject CreatePart(string partName, PrimitiveType primitiveType, Vector3 localPosition, Vector3 localScale, Vector3 localEuler, Material material)
        {
            var part = GameObject.CreatePrimitive(primitiveType);
            part.name = partName;
            part.transform.SetParent(visualRoot, false);
            part.transform.localPosition = localPosition;
            part.transform.localRotation = Quaternion.Euler(localEuler);
            part.transform.localScale = localScale;

            var renderer = part.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = material;
            }

            return part;
        }

        private void CreateSelectionRing(Color color)
        {
            var ringObject = new GameObject(SelectionRingName);
            ringObject.transform.SetParent(transform, false);
            ringObject.transform.localPosition = new Vector3(0f, -1.25f, 0f);

            selectionRing = ringObject.AddComponent<LineRenderer>();
            selectionRing.useWorldSpace = false;
            selectionRing.loop = true;
            selectionRing.positionCount = 96;
            selectionRing.widthMultiplier = 0.055f;
            selectionRing.sharedMaterial = CreateRuntimeMaterial("Selection Ring", color, 0f, 0.1f);

            const float radius = 4.8f;
            for (var i = 0; i < selectionRing.positionCount; i++)
            {
                var angle = (Mathf.PI * 2f * i) / selectionRing.positionCount;
                selectionRing.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius));
            }
        }

        private void CreateLabel(Color statusColor)
        {
            labelRoot = new GameObject(LabelName).transform;
            labelRoot.SetParent(transform, false);
            labelRoot.localPosition = ResolveLabelLocalPosition(Node);

            labelText = labelRoot.gameObject.AddComponent<TextMesh>();
            labelText.anchor = TextAnchor.MiddleCenter;
            labelText.alignment = TextAlignment.Center;
            labelText.fontSize = 42;
            labelText.characterSize = ResolveLabelCharacterSize(Node);
            labelText.color = statusColor;
            RefreshLabel();
            ApplyWorldLabelVisibility();
        }

        private void RefreshLabel()
        {
            if (labelText == null)
            {
                return;
            }

            if (Node == null)
            {
                labelText.text = defaultShipClass;
                return;
            }

            if (IsJanusGatewayNode(Node))
            {
                labelText.text = Node.DisplayLabel + "\nGateway flagship";
                return;
            }

            var live = RuntimeState?.liveState;
            if (live != null && !string.IsNullOrWhiteSpace(live.overall))
            {
                labelText.text = Node.DisplayLabel + "\n" + Node.shipClass + " | " + live.overall;
                return;
            }

            labelText.text = Node.DisplayLabel + "\n" + Node.shipClass + " | " + Node.status;
        }

        private static Vector3 ResolveLabelLocalPosition(FleetNode node)
        {
            if (IsJanusGatewayNode(node))
            {
                return new Vector3(-3.85f, 5.25f, -1.45f);
            }

            return new Vector3(0f, 4.4f, 0f);
        }

        private static float ResolveLabelCharacterSize(FleetNode node)
        {
            return IsJanusGatewayNode(node) ? NodeLabelCharacterSize * 1.12f : NodeLabelCharacterSize;
        }

        private static bool IsJanusGatewayNode(FleetNode node)
        {
            var nodeId = node?.id ?? string.Empty;
            return nodeId.Equals("hapa-spaceship-desktop-hijack", System.StringComparison.OrdinalIgnoreCase) ||
                   nodeId.IndexOf("janus", System.StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void CreateFocusAnchor()
        {
            FocusAnchor = new GameObject(FocusAnchorName).transform;
            FocusAnchor.SetParent(transform, false);
            FocusAnchor.localPosition = new Vector3(0f, 2.2f, -0.4f);
        }

        private void ConfigureSelectionCollider()
        {
            var sphere = GetComponent<SphereCollider>();
            if (sphere == null)
            {
                sphere = gameObject.AddComponent<SphereCollider>();
            }

            sphere.center = new Vector3(0f, 0.25f, 0f);
            sphere.radius = 4.55f;
        }

        private void ClearGeneratedChildren()
        {
            DestroyChild(VisualRootName);
            DestroyChild(LabelName);
            DestroyChild(SelectionRingName);
            DestroyChild(FocusAnchorName);
            DestroyChild(InteriorRootName);
            visualRoot = null;
            labelRoot = null;
            FocusAnchor = null;
            InteriorRoot = null;
            InteriorEntryAnchor = null;
            selectionRing = null;
            labelText = null;
        }

        public void SetInteriorVisible(bool visible)
        {
            if (InteriorRoot != null)
            {
                InteriorRoot.gameObject.SetActive(visible);
            }
        }

        public void SetExteriorVisible(bool visible)
        {
            exteriorVisible = visible;

            if (visualRoot != null)
            {
                visualRoot.gameObject.SetActive(visible);
            }

            if (selectionRing != null)
            {
                selectionRing.gameObject.SetActive(visible);
                selectionRing.enabled = selected && visible;
            }

            var collider = GetComponent<Collider>();
            if (collider != null)
            {
                collider.enabled = visible;
            }

            ApplyWorldLabelVisibility();
        }

        public void SetWorldLabelsSuppressed(bool suppressed)
        {
            worldLabelsSuppressed = suppressed;
            ApplyWorldLabelVisibility();

            var telemetry = GetComponent<HapaNodeControlTelemetry>();
            if (telemetry != null)
            {
                telemetry.SetExteriorLabelSuppressed(suppressed);
            }
        }

        private void ApplyWorldLabelVisibility()
        {
            if (labelRoot != null)
            {
                labelRoot.gameObject.SetActive(exteriorVisible && !worldLabelsSuppressed);
            }
        }

        private void DestroyChild(string childName)
        {
            var child = transform.Find(childName);
            if (child == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Destroy(child.gameObject);
            }
            else
            {
                DestroyImmediate(child.gameObject);
            }
        }

        private static (Color body, Color accent, Color status) ResolvePalette(FleetNode node)
        {
            var palette = node?.visual?.palette ?? string.Empty;
            var status = ResolveStatusColor(node);

            if (palette.Equals("gold", System.StringComparison.OrdinalIgnoreCase))
            {
                return (new Color(0.9f, 0.82f, 0.55f), new Color(1f, 0.58f, 0.16f), status);
            }

            if (palette.Equals("fuchsia", System.StringComparison.OrdinalIgnoreCase))
            {
                return (new Color(0.42f, 0.18f, 0.62f), new Color(1f, 0.18f, 0.72f), status);
            }

            if (palette.Equals("violet", System.StringComparison.OrdinalIgnoreCase))
            {
                return (new Color(0.28f, 0.18f, 0.56f), new Color(0.62f, 0.42f, 1f), status);
            }

            if (palette.Equals("orange", System.StringComparison.OrdinalIgnoreCase))
            {
                return (new Color(0.44f, 0.22f, 0.08f), new Color(1f, 0.48f, 0.12f), status);
            }

            if (palette.Equals("green", System.StringComparison.OrdinalIgnoreCase))
            {
                return (new Color(0.08f, 0.32f, 0.22f), new Color(0.24f, 0.95f, 0.54f), status);
            }

            return (new Color(0.08f, 0.18f, 0.26f), new Color(0.08f, 0.88f, 1f), status);
        }

        private static Color ResolveStatusColor(FleetNode node)
        {
            return ResolveStatusColor(node, null);
        }

        private static Color ResolveStatusColor(FleetNode node, NodeRuntimeStateEntry runtimeState)
        {
            var liveState = runtimeState?.liveState?.overall;
            if (!string.IsNullOrWhiteSpace(liveState))
            {
                var severity = runtimeState.PrimaryLiveSignal()?.severity ?? node?.repoHealth?.severity ?? 0;
                return ResolveStatusColor(liveState, severity);
            }

            var health = node?.repoHealth;
            if (health != null && !string.IsNullOrWhiteSpace(health.state))
            {
                return ResolveStatusColor(health.state, health.severity);
            }

            return ResolveStatusColor(node?.status, 0);
        }

        private static Color ResolveStatusColor(string status, int severity)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                return new Color(0.55f, 0.68f, 1f);
            }

            var normalized = status.Trim().ToLowerInvariant();
            if (normalized is "repair_required" or "dirty" or "needs_repair" or "needs-review")
            {
                return severity >= 3 ? new Color(1f, 0.32f, 0.16f) : new Color(1f, 0.66f, 0.16f);
            }

            return normalized switch
            {
                "active" or "core" or "healthy" or "observed_ok" => new Color(0.2f, 1f, 0.55f),
                "prototype" or "core/prototype" or "watch" => new Color(0.08f, 0.85f, 1f),
                "degraded" or "stale" or "needs-review" or "observed_warn" => new Color(1f, 0.66f, 0.16f),
                "offline" or "blocked" or "error" or "observed_error" or "unavailable" => new Color(1f, 0.2f, 0.24f),
                _ => new Color(0.64f, 0.72f, 1f)
            };
        }

        private static Material CreateRuntimeMaterial(string materialName, Color color, float metallic, float smoothness)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var material = new Material(shader)
            {
                name = "BH Runtime " + materialName
            };

            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", color);
            }

            if (material.HasProperty("_Color"))
            {
                material.SetColor("_Color", color);
            }

            if (material.HasProperty("_Metallic"))
            {
                material.SetFloat("_Metallic", metallic);
            }

            if (material.HasProperty("_Smoothness"))
            {
                material.SetFloat("_Smoothness", smoothness);
            }

            if (material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", color * 0.35f);
            }

            return material;
        }

        private static string ClassKey(string shipClass)
        {
            if (string.IsNullOrWhiteSpace(shipClass))
            {
                return string.Empty;
            }

            var normalized = shipClass.Replace(" ", string.Empty).Replace("-", string.Empty).Trim().ToLowerInvariant();
            if (normalized.Contains("telemetry") || normalized.Contains("sensor") || normalized.Contains("picket") || normalized.Contains("lance"))
            {
                return "sensorpicket";
            }

            if (normalized.Contains("forge") || normalized.Contains("shipyard"))
            {
                return "forgecruiser";
            }

            if (normalized.Contains("archive") || normalized.Contains("canon") || normalized.Contains("truth") || normalized.Contains("kernel"))
            {
                return "archiveark";
            }

            if (normalized.Contains("key") || normalized.Contains("vault") || normalized.Contains("shield"))
            {
                return "keyfrigate";
            }

            if (normalized.Contains("media") || normalized.Contains("foundry"))
            {
                return "mediafoundry";
            }

            if (normalized.Contains("command") || normalized.Contains("carrier") || normalized.Contains("relay") || normalized.Contains("comms"))
            {
                return "coordinatorrelay";
            }

            return normalized;
        }

        private static string SanitizeName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "node";
            }

            foreach (var invalid in System.IO.Path.GetInvalidFileNameChars())
            {
                value = value.Replace(invalid, '_');
            }

            return value.Replace(' ', '_');
        }
    }
}
