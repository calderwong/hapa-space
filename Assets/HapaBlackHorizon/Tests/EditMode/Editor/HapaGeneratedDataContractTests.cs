using System.IO;
using HapaBlackHorizon.Runtime;
using NUnit.Framework;
using UnityEngine;

namespace HapaBlackHorizon.Tests.EditMode
{
    public sealed class HapaGeneratedDataContractTests
    {
        [Test]
        public void UnityGeneratedDataHubIndexesPhase5StandardsArtifacts()
        {
            var json = ReadProjectFile("Assets/HapaBlackHorizon/Data/Generated/unity_generated_data_hub.json");

            Assert.That(json, Does.Contain("\"operatorReady\": true"));
            Assert.That(json, Does.Contain("\"id\": \"phase5_stack_parity_product_audit\""));
            Assert.That(json, Does.Contain("\"id\": \"phase5_hapa_space_feature_parity_matrix\""));
            Assert.That(json, Does.Contain("\"id\": \"phase5_unity_docs_viewer_surface\""));
            Assert.That(json, Does.Contain("\"sourceExists\": true"));
            Assert.That(json, Does.Contain("\"unityCopyExists\": true"));
            Assert.That(json, Does.Contain("\"unityCopyMatchesSource\": true"));
        }

        [Test]
        public void FeatureParityMatrixKeepsRequiredStandardsColumnsAndGapLinks()
        {
            var matrix = ReadProjectFile("docs/FEATURE_PARITY.md");

            Assert.That(matrix, Does.Contain("| Capability | API | CLI | UI | Data source | Auth | Verification | Status |"));
            Assert.That(matrix, Does.Contain("Project identity and source truth"));
            Assert.That(matrix, Does.Contain("Unity README and docs viewer"));
            Assert.That(matrix, Does.Contain("First-party Unity tests"));
            Assert.That(matrix, Does.Contain("phase5-gap-first-party-unity-test-folder"));
            Assert.That(matrix, Does.Contain("phase5-gap-one-command-operator-launch"));
            Assert.That(matrix, Does.Contain("phase5-gap-direct-api-parity-map"));
        }

        [Test]
        public void DocsViewerProofPreservesReadOnlySanitizedContract()
        {
            var json = ReadProjectFile("Assets/HapaBlackHorizon/Data/Generated/phase5_unity_docs_viewer_surface.json");
            var script = ReadProjectFile("Assets/HapaBlackHorizon/Scripts/Runtime/HapaDocsViewerHud.cs");

            Assert.That(json, Does.Contain("\"requiredDocumentsPresent\": 4"));
            Assert.That(json, Does.Contain("\"markdownSanitizerReady\": true"));
            Assert.That(json, Does.Contain("\"sourceCopyReady\": true"));
            Assert.That(json, Does.Contain("\"safeNoHtmlExecution\": true"));
            Assert.That(json, Does.Contain("\"blockingFailureCount\": 0"));
            Assert.That(script, Does.Contain("SanitizeMarkdown"));
            Assert.That(script, Does.Contain("RemoveScriptBlocks"));
            Assert.That(script, Does.Contain("GUIUtility.systemCopyBuffer"));
            Assert.That(script, Does.Contain("public bool ExecutesHtml => false"));
        }

        [Test]
        public void BuildRecipeValidationKeepsMutationChannelsDisabled()
        {
            var json = ReadProjectFile("Assets/HapaBlackHorizon/Data/Generated/build_recipe_validation_report.json");

            Assert.That(json, Does.Contain("\"recipes\": 4"));
            Assert.That(json, Does.Contain("\"valid\": 3"));
            Assert.That(json, Does.Contain("\"invalid\": 1"));
            Assert.That(json, Does.Contain("\"moduleMetadataErrors\": 0"));
            Assert.That(json, Does.Contain("\"prefabWritesEnabled\": false"));
            Assert.That(json, Does.Contain("\"sceneMutationEnabled\": false"));
            Assert.That(json, Does.Contain("recipe_invalid_overbuilt_blackhole_weapon_v001"));
        }

        [Test]
        public void UnityGeneratedDataHubIndexesPhase12ShipParity()
        {
            var hubObject = new GameObject("phase12-hub-loader-test");
            try
            {
                var loader = hubObject.AddComponent<UnityGeneratedDataHubLoader>();
                var hub = loader.LoadDataHub(required: true);
                var artifact = hub.FindArtifact(Phase12ShipParityLoader.ArtifactId);

                Assert.That(artifact, Is.Not.Null);
                Assert.That(artifact.sourceExists, Is.True);
                Assert.That(artifact.unityCopyExists, Is.True);
                Assert.That(artifact.unityCopyMatchesSource, Is.True);
                Assert.That(artifact.summary.nodes, Is.EqualTo(52));
                Assert.That(artifact.summary.specified, Is.EqualTo(52));
                Assert.That(artifact.summary.runtimeShips, Is.GreaterThanOrEqualTo(10));
                Assert.That(artifact.summary.runtimeShips + artifact.summary.prototypeShips, Is.EqualTo(52));
                Assert.That(artifact.summary.walkable, Is.EqualTo(artifact.summary.runtimeShips));
                Assert.That(artifact.summary.unityPending, Is.EqualTo(42));
                Assert.That(artifact.summary.fullParity, Is.Zero);
            }
            finally
            {
                Object.DestroyImmediate(hubObject);
            }
        }

        [Test]
        public void Phase12ShipParityLoaderReadsAllNodeContract()
        {
            var loaderObject = new GameObject("phase12-parity-loader-test");
            try
            {
                var loader = loaderObject.AddComponent<Phase12ShipParityLoader>();
                var parity = loader.LoadParity(required: true);

                Assert.That(loader.HasParity, Is.True);
                Assert.That(parity.summary.nodeCount, Is.EqualTo(52));
                Assert.That(parity.summary.functionallySpecifiedCount, Is.EqualTo(52));
                Assert.That(parity.summary.requiredSystemCount, Is.EqualTo(13));
                Assert.That(parity.summary.runtimeShipCount, Is.GreaterThanOrEqualTo(10));
                Assert.That(parity.summary.runtimeShipCount + parity.summary.prototypeShipCount, Is.EqualTo(52));
                Assert.That(parity.summary.walkableInteriorCount, Is.EqualTo(parity.summary.runtimeShipCount));
                Assert.That(parity.summary.unityRuntimeFunctionalCount, Is.EqualTo(10));
                Assert.That(parity.summary.unityRuntimePendingCount, Is.EqualTo(42));
                Assert.That(parity.summary.fullParityVerifiedCount, Is.Zero);
                Assert.That(parity.safety.doNotClaimFullParityYet, Is.True);
                Assert.That(parity.safety.doNotClaimAllUnityWalkable, Is.True);

                var runtimeSeed = parity.FindNode("hapa-mlx-station");
                Assert.That(runtimeSeed, Is.Not.Null);
                Assert.That(runtimeSeed.currentParityTier, Is.EqualTo("runtime_walkable_reference_seed"));
                Assert.That(runtimeSeed.FindSystem("unity_runtime")?.status, Is.EqualTo("verified"));

                var pilot = parity.FindNode("hapa-drama");
                Assert.That(pilot, Is.Not.Null);
                Assert.That(pilot.currentParityTier, Is.EqualTo("browser_walkable_pilot"));
                Assert.That(pilot.runtimeBacked, Is.True);
                Assert.That(pilot.buildableCard, Is.True);
                Assert.That(pilot.walkableInterior, Is.True);
                Assert.That(pilot.FindSystem("unity_runtime")?.status, Is.EqualTo("acceptance_pending"));
                Assert.That(pilot.blockingGaps[0], Does.Contain("Unity runtime parity"));

                var hapaSpacePilot = parity.FindNode("hapa-space");
                Assert.That(hapaSpacePilot, Is.Not.Null);
                Assert.That(hapaSpacePilot.currentParityTier, Is.EqualTo("browser_walkable_pilot"));
                Assert.That(hapaSpacePilot.runtimeBacked, Is.True);
                Assert.That(hapaSpacePilot.buildableCard, Is.True);
                Assert.That(hapaSpacePilot.walkableInterior, Is.True);
                Assert.That(hapaSpacePilot.FindSystem("unity_runtime")?.status, Is.EqualTo("acceptance_pending"));
                Assert.That(hapaSpacePilot.blockingGaps[0], Does.Contain("Unity runtime parity"));
            }
            finally
            {
                Object.DestroyImmediate(loaderObject);
            }
        }

        [Test]
        public void Phase12ShipParityHudBuildsThreePresenterRows()
        {
            var hudObject = new GameObject("phase12-parity-hud-test");
            try
            {
                var loader = hudObject.AddComponent<Phase12ShipParityLoader>();
                var hud = hudObject.AddComponent<Phase12ShipParityHud>();
                hud.Configure(loader, null);

                var rows = hud.BuildPresenterRows(new[]
                {
                    "hapa-dev-proto",
                    "hapa-mlx-station",
                    "hapa-drama"
                });

                Assert.That(Phase12ShipParityHud.PresenterTitle, Is.EqualTo("SHIP PARITY // PHASE 12"));
                Assert.That(rows, Has.Length.EqualTo(3));
                Assert.That(rows[0], Does.Contain("runtime_walkable_reference_seed"));
                Assert.That(rows[1], Does.Contain("Unity verified"));
                Assert.That(rows[2], Does.Contain("browser_walkable_pilot"));
                Assert.That(rows[2], Does.Contain("acceptance_pending"));
            }
            finally
            {
                Object.DestroyImmediate(hudObject);
            }
        }

        private static string ReadProjectFile(string relativePath)
        {
            var projectRoot = Directory.GetParent(Application.dataPath)?.FullName;
            Assert.That(projectRoot, Is.Not.Null.And.Not.Empty, "Application.dataPath should resolve to a Unity project Assets directory.");

            var path = Path.Combine(projectRoot, relativePath.Replace('/', Path.DirectorySeparatorChar));
            Assert.That(File.Exists(path), Is.True, "Expected first-party Hapa test fixture file at " + path);
            return File.ReadAllText(path);
        }
    }
}
