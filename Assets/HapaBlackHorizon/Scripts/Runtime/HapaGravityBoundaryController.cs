using HapaBlackHorizon.Interaction;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HapaBlackHorizon.Runtime
{
    [DisallowMultipleComponent]
    public sealed class HapaGravityBoundaryController : MonoBehaviour
    {
        private const string BoundaryRootName = "BH_FleetBoundaryVolume";
        private const int BoundarySegments = 160;

        [Header("Runtime Wiring")]
        [SerializeField] private Camera controlledCamera;
        [SerializeField] private Transform orbitCenter;
        [SerializeField] private HapaShipInteriorNavigator interiorNavigator;
        [SerializeField] private HapaInputRouter inputRouter;

        [Header("Fleet Boundary")]
        [SerializeField] private bool clampFleetCamera = true;
        [SerializeField] private float fleetBoundaryRadius = 190f;
        [SerializeField] private float fleetMinimumHeight = 3f;
        [SerializeField] private float fleetMaximumHeight = 72f;

        [Header("Interior Gravity")]
        [SerializeField] private bool clampInteriorCamera = true;
        [SerializeField] private bool enableArtificialGravity = true;
        [SerializeField] private float interiorHalfWidth = 4.35f;
        [SerializeField] private float interiorBackwardPadding = 6.4f;
        [SerializeField] private float interiorForwardPadding = 5.8f;
        [SerializeField] private float interiorEyeHeight = 1.72f;
        [SerializeField] private float interiorMinimumHeight = 1.08f;
        [SerializeField] private float interiorMaximumHeight = 3.1f;
        [SerializeField] private float interiorGravitySmoothTime = 0.12f;
        [SerializeField] private float interiorGravityMaxSpeed = 18f;

        [Header("Boundary Visuals")]
        [SerializeField] private bool drawBoundaryVolume = true;
        [SerializeField] private Color boundaryColor = new Color(0.08f, 0.82f, 1f, 0.72f);
        [SerializeField] private Color gravityColor = new Color(0.28f, 1f, 0.56f, 0.82f);

        private Transform boundaryRoot;
        private float interiorVerticalVelocity;
        private bool lastInsideState;

        public bool HasOrbitCenter => orbitCenter != null;
        public bool IsArtificialGravityEnabled => enableArtificialGravity;
        public bool IsInsideInterior => interiorNavigator != null && interiorNavigator.IsInsideInterior;
        public float FleetBoundaryRadius => fleetBoundaryRadius;

        public void SetBoundaryVisualsEnabled(bool enabled)
        {
            drawBoundaryVolume = enabled;
            if (boundaryRoot != null)
            {
                boundaryRoot.gameObject.SetActive(enabled);
            }

            if (enabled)
            {
                EnsureBoundaryVisuals();
            }
        }

        private void Awake()
        {
            ResolveReferences();
            Physics.gravity = new Vector3(0f, -9.81f, 0f);
            EnsureBoundaryVisuals();
        }

        private void LateUpdate()
        {
            ResolveReferences();

            if (controlledCamera == null)
            {
                return;
            }

            var inside = IsInsideInterior;
            if (inside != lastInsideState)
            {
                interiorVerticalVelocity = 0f;
                lastInsideState = inside;
            }

            if (inside)
            {
                ApplyInteriorGravityAndBounds(interiorNavigator.ActiveInteriorShip);
            }
            else
            {
                ApplyFleetBoundary();
            }
        }

        public void Configure(Transform center, HapaShipInteriorNavigator navigator, HapaInputRouter router = null, Camera camera = null)
        {
            orbitCenter = center != null ? center : orbitCenter;
            interiorNavigator = navigator != null ? navigator : interiorNavigator;
            inputRouter = router != null ? router : inputRouter;
            controlledCamera = camera != null ? camera : controlledCamera;
            ResolveReferences();
            EnsureBoundaryVisuals();
        }

        public bool IsCameraInsideFleetBoundary()
        {
            if (controlledCamera == null)
            {
                return true;
            }

            var center = orbitCenter != null ? orbitCenter.position : Vector3.zero;
            var offset = controlledCamera.transform.position - center;
            var horizontalDistance = new Vector2(offset.x, offset.z).magnitude;
            return horizontalDistance <= fleetBoundaryRadius + 0.1f &&
                   controlledCamera.transform.position.y >= fleetMinimumHeight - 0.1f &&
                   controlledCamera.transform.position.y <= fleetMaximumHeight + 0.1f;
        }

        private void ApplyFleetBoundary()
        {
            if (!clampFleetCamera)
            {
                return;
            }

            var cameraTransform = controlledCamera.transform;
            var center = orbitCenter != null ? orbitCenter.position : Vector3.zero;
            var offset = cameraTransform.position - center;
            var horizontal = new Vector2(offset.x, offset.z);
            var horizontalDistance = horizontal.magnitude;
            var corrected = cameraTransform.position;

            if (horizontalDistance > fleetBoundaryRadius)
            {
                var direction = horizontalDistance > 0.001f
                    ? horizontal / horizontalDistance
                    : Vector2.up;
                corrected.x = center.x + direction.x * fleetBoundaryRadius;
                corrected.z = center.z + direction.y * fleetBoundaryRadius;
            }

            corrected.y = Mathf.Clamp(corrected.y, fleetMinimumHeight, fleetMaximumHeight);
            if ((corrected - cameraTransform.position).sqrMagnitude > 0.0001f)
            {
                cameraTransform.position = corrected;
            }
        }

        private void ApplyInteriorGravityAndBounds(NodeShipView ship)
        {
            if (!clampInteriorCamera || ship == null || ship.InteriorRoot == null)
            {
                return;
            }

            var root = ship.InteriorRoot;
            var localPosition = root.InverseTransformPoint(controlledCamera.transform.position);
            var original = localPosition;

            localPosition.x = Mathf.Clamp(localPosition.x, -interiorHalfWidth, interiorHalfWidth);
            localPosition.z = Mathf.Clamp(
                localPosition.z,
                -interiorBackwardPadding,
                ResolveInteriorForwardLimit(ship) + interiorForwardPadding);

            if (enableArtificialGravity && !HasVerticalOverride())
            {
                localPosition.y = Mathf.SmoothDamp(
                    localPosition.y,
                    interiorEyeHeight,
                    ref interiorVerticalVelocity,
                    Mathf.Max(0.01f, interiorGravitySmoothTime),
                    Mathf.Max(0.01f, interiorGravityMaxSpeed),
                    Time.unscaledDeltaTime);
            }

            localPosition.y = Mathf.Clamp(localPosition.y, interiorMinimumHeight, interiorMaximumHeight);

            if ((localPosition - original).sqrMagnitude > 0.0001f)
            {
                controlledCamera.transform.position = root.TransformPoint(localPosition);
            }
        }

        private float ResolveInteriorForwardLimit(NodeShipView ship)
        {
            var forwardLimit = 17f;
            var rooms = ship.InteriorRoot.GetComponentsInChildren<HapaShipInteriorRoom>(true);
            for (var i = 0; i < rooms.Length; i++)
            {
                if (rooms[i] == null)
                {
                    continue;
                }

                var local = ship.InteriorRoot.InverseTransformPoint(rooms[i].transform.position);
                forwardLimit = Mathf.Max(forwardLimit, local.z);
            }

            return forwardLimit;
        }

        private static bool HasVerticalOverride()
        {
            var keyboard = Keyboard.current;
            return keyboard != null &&
                   (keyboard.eKey.isPressed || keyboard.qKey.isPressed || keyboard.spaceKey.isPressed);
        }

        private void ResolveReferences()
        {
            controlledCamera ??= Camera.main;
            interiorNavigator ??= FindAnyObjectByType<HapaShipInteriorNavigator>();
            inputRouter ??= FindAnyObjectByType<HapaInputRouter>();
        }

        private void EnsureBoundaryVisuals()
        {
            if (!drawBoundaryVolume)
            {
                return;
            }

            if (orbitCenter == null)
            {
                return;
            }

            if (boundaryRoot != null)
            {
                boundaryRoot.SetParent(orbitCenter, false);
                boundaryRoot.localPosition = Vector3.zero;
                return;
            }

            var existing = orbitCenter.Find(BoundaryRootName);
            if (existing != null)
            {
                boundaryRoot = existing;
                return;
            }

            boundaryRoot = new GameObject(BoundaryRootName).transform;
            boundaryRoot.SetParent(orbitCenter, false);
            boundaryRoot.localPosition = Vector3.zero;

            CreateRing("BH_Boundary_Equator", BoundaryPlane.XZ, boundaryColor);
            CreateRing("BH_Boundary_Longitude_XY", BoundaryPlane.XY, boundaryColor * 0.72f);
            CreateRing("BH_Boundary_Longitude_ZY", BoundaryPlane.ZY, gravityColor * 0.72f);
        }

        private void CreateRing(string ringName, BoundaryPlane plane, Color color)
        {
            var ring = new GameObject(ringName);
            ring.transform.SetParent(boundaryRoot, false);

            var line = ring.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.loop = true;
            line.positionCount = BoundarySegments;
            line.widthMultiplier = 0.075f;
            line.sharedMaterial = CreateMaterial(ringName, color, color * 0.55f);

            for (var i = 0; i < BoundarySegments; i++)
            {
                var angle = Mathf.PI * 2f * i / BoundarySegments;
                var x = Mathf.Cos(angle) * fleetBoundaryRadius;
                var y = Mathf.Sin(angle) * fleetBoundaryRadius * 0.42f;
                var z = Mathf.Sin(angle) * fleetBoundaryRadius;
                line.SetPosition(i, plane switch
                {
                    BoundaryPlane.XY => new Vector3(x, y, 0f),
                    BoundaryPlane.ZY => new Vector3(0f, y, z),
                    _ => new Vector3(x, 0f, z)
                });
            }
        }

        private static Material CreateMaterial(string materialName, Color baseColor, Color emission)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var material = new Material(shader)
            {
                name = "BH Runtime " + materialName
            };

            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", baseColor);
            }

            if (material.HasProperty("_Color"))
            {
                material.SetColor("_Color", baseColor);
            }

            if (material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", emission);
            }

            return material;
        }

        private enum BoundaryPlane
        {
            XZ,
            XY,
            ZY
        }
    }
}
