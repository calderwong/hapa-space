using System.IO;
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
