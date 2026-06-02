using HapaBlackHorizon.Interaction;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HapaBlackHorizon.Runtime
{
    [DisallowMultipleComponent]
    public sealed class HapaShipInteriorNavigator : MonoBehaviour
    {
        [SerializeField] private Camera controlledCamera;
        [SerializeField] private HapaInputRouter inputRouter;
        [SerializeField] private ShipSelectionController selectionController;
        [SerializeField] private ShipFocusCamera focusCamera;
        [SerializeField] private Key enterInteriorKey = Key.I;
        [SerializeField] private Key exitInteriorKey = Key.O;
        [SerializeField] private Vector3 entryOffset = new Vector3(0f, 0.12f, -0.65f);
        [SerializeField] private float interiorFieldOfView = 66f;
        [SerializeField] private float interiorNearClipPlane = 0.04f;

        private NodeShipView activeInteriorShip;
        private Vector3 previousCameraPosition;
        private Quaternion previousCameraRotation;
        private float previousFieldOfView;
        private float previousNearClipPlane;

        public bool IsInsideInterior => activeInteriorShip != null;
        public NodeShipView ActiveInteriorShip => activeInteriorShip;
        public bool InteriorReadabilityModeActive => activeInteriorShip != null;
        public bool InteriorReadabilityLightsActive => activeInteriorShip != null && FindInteriorReadabilityLights(activeInteriorShip)?.gameObject.activeInHierarchy == true;

        private void Awake()
        {
            ResolveReferences();
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }

            if (keyboard[enterInteriorKey].wasPressedThisFrame)
            {
                ToggleSelectedInterior();
            }

            if (keyboard[exitInteriorKey].wasPressedThisFrame || (IsInsideInterior && keyboard.escapeKey.wasPressedThisFrame))
            {
                ExitInterior();
            }
        }

        public void Configure(HapaInputRouter router, ShipSelectionController selector)
        {
            inputRouter = router != null ? router : inputRouter;
            selectionController = selector != null ? selector : selectionController;
            ResolveReferences();
        }

        public bool ToggleSelectedInterior()
        {
            if (IsInsideInterior)
            {
                ExitInterior();
                return true;
            }

            return EnterShip(ResolveSelectedShip());
        }

        public bool EnterShip(NodeShipView ship)
        {
            ResolveReferences();

            if (ship == null || !ship.HasWalkableInterior)
            {
                Debug.LogWarning("No walkable Hapa ship interior is available for the selected ship.", this);
                return false;
            }

            if (activeInteriorShip != null && activeInteriorShip != ship)
            {
                activeInteriorShip.SetInteriorVisible(false);
            }

            if (controlledCamera != null)
            {
                previousCameraPosition = controlledCamera.transform.position;
                previousCameraRotation = controlledCamera.transform.rotation;
                previousFieldOfView = controlledCamera.fieldOfView;
                previousNearClipPlane = controlledCamera.nearClipPlane;
            }

            activeInteriorShip = ship;
            activeInteriorShip.SetInteriorVisible(true);
            focusCamera?.Clear();
            SetGlobalWorldLabelsSuppressed(true);
            ApplyInteriorReadabilityMode(activeInteriorShip);
            SetInteriorReadabilityLights(activeInteriorShip, true);

            var anchor = activeInteriorShip.InteriorEntryAnchor;
            if (controlledCamera != null && anchor != null)
            {
                controlledCamera.fieldOfView = Mathf.Clamp(interiorFieldOfView, 48f, 78f);
                controlledCamera.nearClipPlane = Mathf.Min(previousNearClipPlane, interiorNearClipPlane);

                var cameraPosition = anchor.TransformPoint(entryOffset);
                var lookTarget = ResolveInteriorLookTarget(activeInteriorShip, anchor);
                var lookDirection = lookTarget - cameraPosition;
                if (lookDirection.sqrMagnitude < 0.01f)
                {
                    lookDirection = anchor.forward;
                }

                controlledCamera.transform.SetPositionAndRotation(
                    cameraPosition,
                    Quaternion.LookRotation(lookDirection, Vector3.up));
            }

            Debug.Log($"Entered walkable Hapa interior for {activeInteriorShip.Node?.id ?? activeInteriorShip.name}. Press O or Esc to exit.", this);
            return true;
        }

        public void ExitInterior()
        {
            if (activeInteriorShip == null)
            {
                return;
            }

            activeInteriorShip.SetInteriorVisible(false);
            SetInteriorReadabilityLights(activeInteriorShip, false);
            SetGlobalWorldLabelsSuppressed(false);

            if (controlledCamera != null)
            {
                controlledCamera.transform.SetPositionAndRotation(previousCameraPosition, previousCameraRotation);
                controlledCamera.fieldOfView = previousFieldOfView > 1f ? previousFieldOfView : controlledCamera.fieldOfView;
                controlledCamera.nearClipPlane = previousNearClipPlane > 0.001f ? previousNearClipPlane : controlledCamera.nearClipPlane;
            }

            Debug.Log($"Exited walkable Hapa interior for {activeInteriorShip.Node?.id ?? activeInteriorShip.name}.", this);
            activeInteriorShip = null;
        }

        private NodeShipView ResolveSelectedShip()
        {
            if (inputRouter != null && inputRouter.SelectedShip != null)
            {
                return inputRouter.SelectedShip;
            }

            return selectionController != null ? selectionController.SelectedShip : null;
        }

        private void ResolveReferences()
        {
            controlledCamera ??= Camera.main;
            inputRouter ??= FindAnyObjectByType<HapaInputRouter>();
            selectionController ??= FindAnyObjectByType<ShipSelectionController>();
            focusCamera ??= FindAnyObjectByType<ShipFocusCamera>();
        }

        private static void SetGlobalWorldLabelsSuppressed(bool suppressed)
        {
            var ships = FindObjectsByType<NodeShipView>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (var i = 0; i < ships.Length; i++)
            {
                if (ships[i] != null)
                {
                    ships[i].SetWorldLabelsSuppressed(suppressed);
                }
            }
        }

        private static void ApplyInteriorReadabilityMode(NodeShipView ship)
        {
            if (ship == null || ship.InteriorRoot == null)
            {
                return;
            }

            var texts = ship.InteriorRoot.GetComponentsInChildren<TextMesh>(true);
            for (var i = 0; i < texts.Length; i++)
            {
                var text = texts[i];
                if (text == null)
                {
                    continue;
                }

                if (text.name == "BH_InteriorNodeLabel")
                {
                    text.gameObject.SetActive(false);
                    continue;
                }

                if (text.name == "BH_RoomLabel")
                {
                    text.characterSize = Mathf.Min(text.characterSize, 0.014f);
                    text.fontSize = Mathf.Min(text.fontSize, 24);
                    continue;
                }

                if (text.name.Contains("Telemetry") || text.name.Contains("Wayfinding") || text.name.Contains("PanelSurface"))
                {
                    text.characterSize = Mathf.Min(text.characterSize, 0.013f);
                    text.fontSize = Mathf.Min(text.fontSize, 22);
                }
            }
        }

        private static Vector3 ResolveInteriorLookTarget(NodeShipView ship, Transform fallbackAnchor)
        {
            if (ship?.InteriorRoot == null)
            {
                return fallbackAnchor.position + fallbackAnchor.forward * 5f;
            }

            var rooms = ship.InteriorRoot.GetComponentsInChildren<HapaShipInteriorRoom>(true);
            if (rooms.Length > 0 && rooms[0] != null)
            {
                return rooms[0].transform.position + Vector3.up * 1.2f + rooms[0].transform.forward * 1.8f;
            }

            return ship.InteriorRoot.position + ship.InteriorRoot.forward * 4.5f + Vector3.up * 1.2f;
        }

        private static Transform FindInteriorReadabilityLights(NodeShipView ship)
        {
            if (ship?.InteriorRoot == null)
            {
                return null;
            }

            var transforms = ship.InteriorRoot.GetComponentsInChildren<Transform>(true);
            for (var i = 0; i < transforms.Length; i++)
            {
                if (transforms[i] != null && transforms[i].name == "BH_InteriorReadabilityLights")
                {
                    return transforms[i];
                }
            }

            return null;
        }

        private static void SetInteriorReadabilityLights(NodeShipView ship, bool active)
        {
            if (ship?.InteriorRoot == null)
            {
                return;
            }

            var transforms = ship.InteriorRoot.GetComponentsInChildren<Transform>(true);
            for (var i = 0; i < transforms.Length; i++)
            {
                if (transforms[i] != null && transforms[i].name == "BH_InteriorReadabilityLights")
                {
                    transforms[i].gameObject.SetActive(active);
                }
            }
        }
    }
}
