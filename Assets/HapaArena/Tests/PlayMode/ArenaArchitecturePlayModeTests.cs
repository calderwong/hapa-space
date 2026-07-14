using System.Collections;
using Hapa.Arena.Content;
using Hapa.Arena.Presentation;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Hapa.Arena.Tests.PlayMode
{
    public sealed class ArenaArchitecturePlayModeTests
    {
        [UnityTest]
        public IEnumerator BootstrapInitializesOnlyAfterExplicitWiring()
        {
            var root = new GameObject("test-composition");
            var surface = new GameObject("surface").transform;
            var airspace = new GameObject("airspace").transform;
            var hud = new GameObject("hud").transform;
            var cameraObject = new GameObject("camera");
            var camera = cameraObject.AddComponent<Camera>();
            var catalog = ScriptableObject.CreateInstance<ArenaPresentationCatalog>();
            var bootstrap = root.AddComponent<ArenaBootstrap>();
            bootstrap.Configure(surface, airspace, hud, camera, catalog);
            bootstrap.Initialize();
            yield return null;
            Assert.That(bootstrap.IsInitialized, Is.True);
            Assert.That(bootstrap.Projection, Is.Not.Null);
            Object.Destroy(root);
            Object.Destroy(surface.gameObject);
            Object.Destroy(airspace.gameObject);
            Object.Destroy(hud.gameObject);
            Object.Destroy(cameraObject);
            Object.Destroy(catalog);
        }
    }
}
