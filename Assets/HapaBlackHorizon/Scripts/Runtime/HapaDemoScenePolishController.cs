using System.Collections.Generic;
using UnityEngine;

namespace HapaBlackHorizon.Runtime
{
    [DisallowMultipleComponent]
    public sealed class HapaDemoScenePolishController : MonoBehaviour
    {
        private const string RigName = "BH_DemoScenePolishRig";
        private const string LightPrefix = "BH_DemoPolishLight_";
        private const string MarkerPrefix = "BH_DemoPolishRouteMarker_";
        private const string WaypointPrefix = "BH_DemoPolishCameraWaypoint_";
        private const string StatusAnchorPrefix = "BH_DemoPolishStatusAnchor_";

        [SerializeField] private bool applyOnConfigure = true;
        [SerializeField] private Color ambientLift = new Color(0.078f, 0.086f, 0.132f);
        [SerializeField] private Color cyanAccent = new Color(0.2f, 0.92f, 1f, 1f);
        [SerializeField] private Color goldAccent = new Color(1f, 0.76f, 0.28f, 1f);
        [SerializeField] private Color magentaAccent = new Color(0.95f, 0.22f, 1f, 1f);

        private Transform rigRoot;

        public bool IsApplied => rigRoot != null;
        public int RuntimeLightCount { get; private set; }
        public int RouteMarkerCount { get; private set; }
        public int CameraWaypointCount { get; private set; }
        public int StatusAnchorCount { get; private set; }
        public bool RcRouteOnly { get; private set; }

        public void Configure(Transform stagingRoot, Transform orbitCenter, IReadOnlyList<NodeShipView> ships)
        {
            if (applyOnConfigure)
            {
                ApplyPolish(stagingRoot, orbitCenter, ships);
            }
        }

        public void ApplyPolish(Transform stagingRoot, Transform orbitCenter, IReadOnlyList<NodeShipView> ships)
        {
            RuntimeLightCount = 0;
            RouteMarkerCount = 0;
            CameraWaypointCount = 0;
            StatusAnchorCount = 0;
            RcRouteOnly = true;

            if (stagingRoot == null)
            {
                return;
            }

            DestroyExistingRig(stagingRoot);

            rigRoot = new GameObject(RigName).transform;
            rigRoot.SetParent(stagingRoot, false);
            rigRoot.localPosition = Vector3.zero;

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = ambientLift;

            var center = orbitCenter != null ? orbitCenter.localPosition : Vector3.zero;
            CreateLight("OpeningKey", LightType.Directional, center + new Vector3(-18f, 42f, -28f), Quaternion.Euler(48f, -32f, 0f), new Color(0.7f, 0.92f, 1f), 1.15f, 0f);
            CreateLight("FleetFill", LightType.Point, center + new Vector3(0f, 34f, -46f), Quaternion.identity, cyanAccent, 2.15f, 165f);
            CreateLight("ArtifactRim", LightType.Point, center + new Vector3(0f, 15f, 26f), Quaternion.identity, magentaAccent, 1.65f, 120f);
            CreateLight("InteriorWarmCue", LightType.Point, center + new Vector3(-18f, 10f, 18f), Quaternion.identity, goldAccent, 1.35f, 78f);

            CreateRouteMarker("OpeningFleet", center + new Vector3(0f, 0.25f, -54f), cyanAccent);
            CreateRouteMarker("FocusNode", ResolveShipPoint(ships, "hapa-telemetry-node", center + new Vector3(-16f, 0.25f, -22f)), magentaAccent);
            CreateRouteMarker("InteriorEntry", ResolveShipPoint(ships, "hapa-dev-proto", center + new Vector3(16f, 0.25f, -18f)), goldAccent);

            CreateCameraWaypoint("OpeningFleet", center + new Vector3(0f, 125f, -260f));
            CreateCameraWaypoint("FocusedTelemetry", ResolveShipPoint(ships, "hapa-telemetry-node", center) + new Vector3(0f, 14f, -25f));
            CreateCameraWaypoint("InteriorCutaway", ResolveShipPoint(ships, "hapa-dev-proto", center) + new Vector3(0f, 8f, -12f));

            CreateStatusAnchor("CutlineRuntime", center + new Vector3(-32f, 7f, -48f));
            CreateStatusAnchor("PhoneGate", center + new Vector3(32f, 7f, -48f));
            CreateStatusAnchor("ReviewGate", center + new Vector3(0f, 7f, 42f));
        }

        private void CreateLight(string id, LightType type, Vector3 localPosition, Quaternion localRotation, Color color, float intensity, float range)
        {
            var lightObject = new GameObject(LightPrefix + id);
            lightObject.transform.SetParent(rigRoot, false);
            lightObject.transform.localPosition = localPosition;
            lightObject.transform.localRotation = localRotation;

            var light = lightObject.AddComponent<Light>();
            light.type = type;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.shadows = LightShadows.None;
            RuntimeLightCount++;
        }

        private void CreateRouteMarker(string id, Vector3 localPosition, Color color)
        {
            var marker = new GameObject(MarkerPrefix + id);
            marker.transform.SetParent(rigRoot, false);
            marker.transform.localPosition = localPosition;

            var ring = marker.AddComponent<LineRenderer>();
            ring.useWorldSpace = false;
            ring.loop = true;
            ring.positionCount = 64;
            ring.widthMultiplier = 0.055f;
            ring.sharedMaterial = CreateUnlitMaterial("Route " + id, color);

            const float radius = 3.1f;
            for (var i = 0; i < ring.positionCount; i++)
            {
                var angle = Mathf.PI * 2f * i / ring.positionCount;
                ring.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius));
            }

            RouteMarkerCount++;
        }

        private void CreateCameraWaypoint(string id, Vector3 localPosition)
        {
            var waypoint = new GameObject(WaypointPrefix + id);
            waypoint.transform.SetParent(rigRoot, false);
            waypoint.transform.localPosition = localPosition;
            CameraWaypointCount++;
        }

        private void CreateStatusAnchor(string id, Vector3 localPosition)
        {
            var anchor = new GameObject(StatusAnchorPrefix + id);
            anchor.transform.SetParent(rigRoot, false);
            anchor.transform.localPosition = localPosition;
            StatusAnchorCount++;
        }

        private static Vector3 ResolveShipPoint(IReadOnlyList<NodeShipView> ships, string nodeId, Vector3 fallback)
        {
            if (ships == null)
            {
                return fallback;
            }

            for (var i = 0; i < ships.Count; i++)
            {
                var ship = ships[i];
                if (ship?.Node == null || !string.Equals(ship.Node.id, nodeId, System.StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                return ship.FocusAnchor != null ? ship.FocusAnchor.position : ship.transform.position;
            }

            return fallback;
        }

        private static Material CreateUnlitMaterial(string materialName, Color color)
        {
            var shader = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Sprites/Default") ?? Shader.Find("Standard");
            var material = new Material(shader)
            {
                name = "BH Demo Polish " + materialName
            };

            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", color);
            }

            if (material.HasProperty("_Color"))
            {
                material.SetColor("_Color", color);
            }

            if (material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", color * 1.35f);
            }

            return material;
        }

        private void DestroyExistingRig(Transform stagingRoot)
        {
            var existing = stagingRoot.Find(RigName);
            if (existing == null)
            {
                rigRoot = null;
                return;
            }

            if (Application.isPlaying)
            {
                Destroy(existing.gameObject);
            }
            else
            {
                DestroyImmediate(existing.gameObject);
            }

            rigRoot = null;
        }
    }
}
