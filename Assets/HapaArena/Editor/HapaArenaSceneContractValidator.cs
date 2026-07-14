using System;
using Hapa.Arena.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Hapa.Arena.Editor
{
    public static class HapaArenaSceneContractValidator
    {
        [MenuItem("Hapa/Arena/Validate Foundation Scene")]
        public static void ValidateFoundationScene()
        {
            var scene = EditorSceneManager.OpenScene(HapaArenaSceneBuilder.ScenePath, OpenSceneMode.Single);
            var bootstraps = UnityEngine.Object.FindObjectsByType<ArenaBootstrap>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (bootstraps.Length != 1) throw new InvalidOperationException($"Expected one ArenaBootstrap, found {bootstraps.Length}.");
            var bootstrap = bootstraps[0];
            bootstrap.ValidateReferences();
            if (bootstrap.gameObject.name != "HapaArena_CompositionRoot") throw new InvalidOperationException("Composition root name drifted.");
            if (bootstrap.SurfaceRoot.parent != bootstrap.transform || bootstrap.AirspaceRoot.parent != bootstrap.transform || bootstrap.HudRoot.parent != bootstrap.transform)
                throw new InvalidOperationException("Arena roots must be explicit children of the composition root.");
            if (scene.path.Contains("HapaBlackHorizon")) throw new InvalidOperationException("Arena scene must not claim the legacy Black Horizon scene.");
            Debug.Log("[Hapa Arena] Foundation scene contract valid.");
        }
    }
}
