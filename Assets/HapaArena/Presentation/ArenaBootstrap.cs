using System;
using Hapa.Arena.Client;
using Hapa.Arena.Content;
using UnityEngine;

namespace Hapa.Arena.Presentation
{
    [DefaultExecutionOrder(-10000)]
    [DisallowMultipleComponent]
    public sealed class ArenaBootstrap : MonoBehaviour
    {
        [SerializeField] private Transform surfaceRoot;
        [SerializeField] private Transform airspaceRoot;
        [SerializeField] private Transform hudRoot;
        [SerializeField] private Camera arenaCamera;
        [SerializeField] private ArenaPresentationCatalog presentationCatalog;
        [SerializeField] private bool initializeOnAwake = true;

        public bool IsInitialized { get; private set; }
        public ArenaEventProjection Projection { get; private set; }
        public Transform SurfaceRoot => surfaceRoot;
        public Transform AirspaceRoot => airspaceRoot;
        public Transform HudRoot => hudRoot;
        public Camera ArenaCamera => arenaCamera;
        public ArenaPresentationCatalog PresentationCatalog => presentationCatalog;

        private void Awake()
        {
            if (!initializeOnAwake) return;
            if (surfaceRoot == null || airspaceRoot == null || hudRoot == null || arenaCamera == null || presentationCatalog == null) return;
            Initialize();
        }

        public void Configure(Transform surface, Transform airspace, Transform hud, Camera camera, ArenaPresentationCatalog catalog)
        {
            if (IsInitialized) throw new InvalidOperationException("ArenaBootstrap cannot be rewired after initialization.");
            surfaceRoot = surface;
            airspaceRoot = airspace;
            hudRoot = hud;
            arenaCamera = camera;
            presentationCatalog = catalog;
        }

        public void Initialize()
        {
            if (IsInitialized) return;
            ValidateReferences();
            Projection = new ArenaEventProjection();
            IsInitialized = true;
        }

        public void ValidateReferences()
        {
            if (surfaceRoot == null) throw new InvalidOperationException("ArenaBootstrap requires an Inspector-wired SurfaceRoot.");
            if (airspaceRoot == null) throw new InvalidOperationException("ArenaBootstrap requires an Inspector-wired AirspaceRoot.");
            if (hudRoot == null) throw new InvalidOperationException("ArenaBootstrap requires an Inspector-wired HudRoot.");
            if (arenaCamera == null) throw new InvalidOperationException("ArenaBootstrap requires an Inspector-wired ArenaCamera.");
            if (presentationCatalog == null) throw new InvalidOperationException("ArenaBootstrap requires an authored presentation catalog.");
        }
    }
}
