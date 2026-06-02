using System;
using System.IO;
using UnityEngine;

namespace HapaBlackHorizon.Runtime
{
    [Serializable]
    public sealed class BuildRecipeValidationReport
    {
        public string schemaVersion;
        public string generatedAt;
        public string validatorVersion;
        public BuildRecipeValidationSource source = new BuildRecipeValidationSource();
        public BuildRecipeValidationSummary summary = new BuildRecipeValidationSummary();
        public BuildRecipeValidationResult[] results = Array.Empty<BuildRecipeValidationResult>();
        public BuildRecipeValidationSafety safety = new BuildRecipeValidationSafety();

        public BuildRecipeValidationResult FindResult(string recipeId)
        {
            if (string.IsNullOrWhiteSpace(recipeId) || results == null)
            {
                return null;
            }

            for (var i = 0; i < results.Length; i++)
            {
                var result = results[i];
                if (result != null && string.Equals(result.id, recipeId, StringComparison.OrdinalIgnoreCase))
                {
                    return result;
                }
            }

            return null;
        }
    }

    [Serializable]
    public sealed class BuildRecipeValidationSource
    {
        public string recipeSetId;
        public string recipeHash;
        public string moduleLibraryId;
        public string moduleLibraryHash;
        public int knownShipCards;
        public string unityProject;
    }

    [Serializable]
    public sealed class BuildRecipeValidationSummary
    {
        public int recipes;
        public int valid;
        public int invalid;
        public int errors;
        public int warnings;
        public int modulesAvailable;
        public int modulesWithPlacementHints;
        public int modulesWithScaleRanges;
        public int modulesWithSymmetryHints;
        public int modulesWithCostBands;
        public int modulesWithNodeRoles;
        public int modulesWithVariantDestinations;
        public int moduleMetadataErrors;
        public int moduleMetadataWarnings;
    }

    [Serializable]
    public sealed class BuildRecipeValidationResult
    {
        public string id;
        public string kind;
        public string role;
        public string targetNodeId;
        public string status;
        public int moduleBindings;
        public int moduleInstances;
        public int moduleUnits;
        public int trianglesLod0Estimate;
        public string[] usedModules = Array.Empty<string>();
        public string[] usedCategories = Array.Empty<string>();
        public string[] canonTagsResolved = Array.Empty<string>();
        public string[] errors = Array.Empty<string>();
        public string[] warnings = Array.Empty<string>();
        public string recipeHash;
    }

    [Serializable]
    public sealed class BuildRecipeValidationSafety
    {
        public bool prefabWritesEnabled;
        public bool sceneMutationEnabled;
        public string rule;
    }

    [DisallowMultipleComponent]
    public sealed class BuildRecipeValidationLoader : MonoBehaviour
    {
        private const string GeneratedValidationReportPath = "Assets/HapaBlackHorizon/Data/Generated/build_recipe_validation_report.json";

        [SerializeField] private TextAsset validationReportAsset;
        [SerializeField] private string[] validationReportSearchPaths =
        {
            GeneratedValidationReportPath
        };

        public BuildRecipeValidationReport CurrentReport { get; private set; }
        public string LoadedReportPath { get; private set; }
        public bool HasReport => CurrentReport?.summary != null && CurrentReport.summary.recipes > 0;
        public int RecipeCount => CurrentReport?.summary?.recipes ?? 0;
        public int ValidRecipeCount => CurrentReport?.summary?.valid ?? 0;
        public int InvalidRecipeCount => CurrentReport?.summary?.invalid ?? 0;
        public int ErrorCount => CurrentReport?.summary?.errors ?? 0;
        public int WarningCount => CurrentReport?.summary?.warnings ?? 0;
        public int ModulesAvailable => CurrentReport?.summary?.modulesAvailable ?? 0;
        public int ModulesWithPlacementHints => CurrentReport?.summary?.modulesWithPlacementHints ?? 0;
        public int ModulesWithScaleRanges => CurrentReport?.summary?.modulesWithScaleRanges ?? 0;
        public int ModulesWithSymmetryHints => CurrentReport?.summary?.modulesWithSymmetryHints ?? 0;
        public int ModulesWithCostBands => CurrentReport?.summary?.modulesWithCostBands ?? 0;
        public int ModulesWithNodeRoles => CurrentReport?.summary?.modulesWithNodeRoles ?? 0;
        public int ModulesWithVariantDestinations => CurrentReport?.summary?.modulesWithVariantDestinations ?? 0;
        public int ModuleMetadataErrors => CurrentReport?.summary?.moduleMetadataErrors ?? 0;
        public int ModuleMetadataWarnings => CurrentReport?.summary?.moduleMetadataWarnings ?? 0;
        public bool PrefabWritesEnabled => CurrentReport?.safety?.prefabWritesEnabled ?? false;
        public bool SceneMutationEnabled => CurrentReport?.safety?.sceneMutationEnabled ?? false;

        public BuildRecipeValidationReport LoadReport(bool required = false)
        {
            string json = null;
            LoadedReportPath = null;

            if (validationReportAsset != null)
            {
                json = validationReportAsset.text;
                LoadedReportPath = validationReportAsset.name;
            }
            else
            {
                json = ReadFirstAvailable(out var sourcePath);
                LoadedReportPath = sourcePath;
            }

            if (string.IsNullOrWhiteSpace(json))
            {
                CurrentReport = null;
                if (required)
                {
                    throw new FileNotFoundException("No build recipe validation report found at " + GeneratedValidationReportPath + ".");
                }

                return null;
            }

            CurrentReport = JsonUtility.FromJson<BuildRecipeValidationReport>(json);
            Normalize(CurrentReport);
            return CurrentReport;
        }

        public BuildRecipeValidationResult FindResult(string recipeId)
        {
            return CurrentReport?.FindResult(recipeId);
        }

        private string ReadFirstAvailable(out string sourcePath)
        {
            EnsureSearchPaths();
            foreach (var candidate in validationReportSearchPaths)
            {
                if (string.IsNullOrWhiteSpace(candidate))
                {
                    continue;
                }

                var absolutePath = ToAbsoluteProjectPath(candidate);
                if (!File.Exists(absolutePath))
                {
                    continue;
                }

                sourcePath = candidate;
                return File.ReadAllText(absolutePath);
            }

            sourcePath = null;
            return null;
        }

        private void EnsureSearchPaths()
        {
            if (validationReportSearchPaths != null && validationReportSearchPaths.Length > 0)
            {
                return;
            }

            validationReportSearchPaths = new[] { GeneratedValidationReportPath };
        }

        private static string ToAbsoluteProjectPath(string assetOrAbsolutePath)
        {
            if (Path.IsPathRooted(assetOrAbsolutePath))
            {
                return assetOrAbsolutePath;
            }

            var projectRoot = Directory.GetParent(Application.dataPath)?.FullName;
            return string.IsNullOrEmpty(projectRoot)
                ? assetOrAbsolutePath
                : Path.Combine(projectRoot, assetOrAbsolutePath);
        }

        private static void Normalize(BuildRecipeValidationReport report)
        {
            if (report == null)
            {
                throw new InvalidDataException("Build recipe validation report JSON could not be parsed.");
            }

            report.source ??= new BuildRecipeValidationSource();
            report.summary ??= new BuildRecipeValidationSummary();
            report.results ??= Array.Empty<BuildRecipeValidationResult>();
            report.safety ??= new BuildRecipeValidationSafety();

            for (var i = 0; i < report.results.Length; i++)
            {
                var result = report.results[i] ?? new BuildRecipeValidationResult();
                report.results[i] = result;
                result.usedModules ??= Array.Empty<string>();
                result.usedCategories ??= Array.Empty<string>();
                result.canonTagsResolved ??= Array.Empty<string>();
                result.errors ??= Array.Empty<string>();
                result.warnings ??= Array.Empty<string>();
            }
        }
    }
}
