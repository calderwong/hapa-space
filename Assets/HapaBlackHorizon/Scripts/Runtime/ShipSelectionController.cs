using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HapaBlackHorizon.Runtime
{
    [DisallowMultipleComponent]
    public sealed class ShipSelectionController : MonoBehaviour
    {
        [SerializeField] private Camera controlledCamera;
        [SerializeField] private RepoStateHud repoStateHud;
        [SerializeField] private float flySpeed = 26f;
        [SerializeField] private float sprintMultiplier = 2.4f;
        [SerializeField] private float mouseSensitivity = 0.12f;
        [SerializeField] private float focusDistance = 15f;

        private readonly List<NodeShipView> ships = new List<NodeShipView>();
        private NodeShipView selectedShip;
        private float yaw;
        private float pitch;

        public NodeShipView SelectedShip => selectedShip;
        public int RegisteredShipCount => ships.Count;

        public void SetCameraPose(Vector3 position, Vector3 lookTarget)
        {
            if (controlledCamera == null)
            {
                controlledCamera = GetComponent<Camera>() ?? Camera.main;
            }

            if (controlledCamera == null)
            {
                return;
            }

            controlledCamera.transform.position = position;
            controlledCamera.transform.rotation = Quaternion.LookRotation(lookTarget - position, Vector3.up);
            controlledCamera.fieldOfView = Mathf.Max(controlledCamera.fieldOfView, 62f);
            controlledCamera.farClipPlane = Mathf.Max(controlledCamera.farClipPlane, 1000f);

            var euler = controlledCamera.transform.rotation.eulerAngles;
            yaw = euler.y;
            pitch = NormalizePitch(euler.x);
        }

        public void RegisterShips(IReadOnlyList<NodeShipView> views)
        {
            ships.Clear();

            if (views != null)
            {
                for (var i = 0; i < views.Count; i++)
                {
                    if (views[i] != null)
                    {
                        ships.Add(views[i]);
                    }
                }
            }
        }

        public void Select(NodeShipView ship)
        {
            if (selectedShip == ship)
            {
                repoStateHud?.SetSelected(ship);
                return;
            }

            if (selectedShip != null)
            {
                selectedShip.SetSelected(false);
            }

            selectedShip = ship;

            if (selectedShip != null)
            {
                selectedShip.SetSelected(true);
            }

            repoStateHud?.SetSelected(selectedShip);
        }

        private void Awake()
        {
            if (controlledCamera == null)
            {
                controlledCamera = GetComponent<Camera>() ?? Camera.main;
            }

            if (repoStateHud == null)
            {
                repoStateHud = Object.FindAnyObjectByType<RepoStateHud>();
            }

            if (controlledCamera != null)
            {
                var euler = controlledCamera.transform.rotation.eulerAngles;
                yaw = euler.y;
                pitch = NormalizePitch(euler.x);
            }
        }

        private void Update()
        {
            HandleSelectionInput();
            HandleCameraInput();
        }

        private void HandleSelectionInput()
        {
            var keyboard = Keyboard.current;
            var mouse = Mouse.current;

            if (keyboard != null)
            {
                if (keyboard.tabKey.wasPressedThisFrame)
                {
                    SelectNextShip();
                }

                if (keyboard.escapeKey.wasPressedThisFrame)
                {
                    Select(null);
                }

                if (keyboard.fKey.wasPressedThisFrame)
                {
                    FocusSelectedShip();
                }
            }

            if (mouse == null || controlledCamera == null || !mouse.leftButton.wasPressedThisFrame)
            {
                return;
            }

            var ray = controlledCamera.ScreenPointToRay(mouse.position.ReadValue());
            if (!Physics.Raycast(ray, out var hit, 1000f))
            {
                return;
            }

            var view = hit.collider.GetComponentInParent<NodeShipView>();
            if (view != null)
            {
                Select(view);
            }
        }

        private void HandleCameraInput()
        {
            if (controlledCamera == null)
            {
                return;
            }

            var keyboard = Keyboard.current;
            var mouse = Mouse.current;
            var cameraTransform = controlledCamera.transform;

            if (mouse != null && mouse.rightButton.isPressed)
            {
                var delta = mouse.delta.ReadValue();
                yaw += delta.x * mouseSensitivity;
                pitch = Mathf.Clamp(pitch - delta.y * mouseSensitivity, -82f, 82f);
                cameraTransform.rotation = Quaternion.Euler(pitch, yaw, 0f);
            }

            if (keyboard == null)
            {
                return;
            }

            var movement = Vector3.zero;
            if (keyboard.wKey.isPressed)
            {
                movement += cameraTransform.forward;
            }

            if (keyboard.sKey.isPressed)
            {
                movement -= cameraTransform.forward;
            }

            if (keyboard.dKey.isPressed)
            {
                movement += cameraTransform.right;
            }

            if (keyboard.aKey.isPressed)
            {
                movement -= cameraTransform.right;
            }

            if (keyboard.eKey.isPressed)
            {
                movement += Vector3.up;
            }

            if (keyboard.qKey.isPressed)
            {
                movement -= Vector3.up;
            }

            if (movement.sqrMagnitude <= 0.001f)
            {
                return;
            }

            var speed = keyboard.leftShiftKey.isPressed ? flySpeed * sprintMultiplier : flySpeed;
            cameraTransform.position += movement.normalized * speed * Time.unscaledDeltaTime;
        }

        private void SelectNextShip()
        {
            if (ships.Count == 0)
            {
                return;
            }

            var currentIndex = selectedShip == null ? -1 : ships.IndexOf(selectedShip);
            var nextIndex = (currentIndex + 1) % ships.Count;
            Select(ships[nextIndex]);
        }

        private void FocusSelectedShip()
        {
            if (selectedShip == null || controlledCamera == null)
            {
                return;
            }

            var targetTransform = selectedShip.FocusAnchor != null ? selectedShip.FocusAnchor : selectedShip.transform;
            var target = targetTransform.position;
            var offset = selectedShip.transform.forward * -focusDistance + Vector3.up * Mathf.Max(5f, focusDistance * 0.35f);
            controlledCamera.transform.position = target + offset;
            controlledCamera.transform.LookAt(target, Vector3.up);

            var euler = controlledCamera.transform.rotation.eulerAngles;
            yaw = euler.y;
            pitch = NormalizePitch(euler.x);
        }

        private static float NormalizePitch(float angle)
        {
            return angle > 180f ? angle - 360f : angle;
        }
    }
}
