using System;
using System.IO;
using UnityEngine;

namespace HapaBlackHorizon.Runtime
{
    [Serializable]
    public sealed class BuildRecipePromotionProtocolDocument
    {
        public string schemaVersion;
        public string generatedAt;
        public string protocolId;
        public string truthStatus;
        public bool safeMode;
        public bool promotionEnabled;
        public bool requiresHumanConfirmation;
        public string confirmationCommand;
        public string confirmationPhrase;
        public BuildRecipePromotionSource source = new BuildRecipePromotionSource();
        public BuildRecipePromotionSummary summary = new BuildRecipePromotionSummary();
        public string[] forbiddenUntilConfirmed = Array.Empty<string>();
        public BuildRecipePromotionReviewEntry[] reviewQueue = Array.Empty<BuildRecipePromotionReviewEntry>();
        public string mvpAction;

        public BuildRecipePromotionReviewEntry FindEntry(string recipeId)
        {
            if (string.IsNullOrWhiteSpace(recipeId) || reviewQueue == null)
            {
                return null;
            }

            for (var i = 0; i < reviewQueue.Length; i++)
            {
                var entry = reviewQueue[i];
                if (entry != null && string.Equals(entry.recipeId, recipeId, StringComparison.OrdinalIgnoreCase))
                {
                    return entry;
                }
            }

            return null;
        }
    }

    [Serializable]
    public sealed class BuildRecipePromotionSource
    {
        public string recipeSetId;
        public string validationReportGeneratedAt;
        public string validatorVersion;
        public string recipeHash;
        public string moduleLibraryHash;
    }

    [Serializable]
    public sealed class BuildRecipePromotionSummary
    {
        public int validRecipes;
        public int reviewEntries;
        public int promotionEnabled;
        public int humanConfirmationRequired;
        public bool mutationDisabled;
    }

    [Serializable]
    public sealed class BuildRecipePromotionReviewEntry
    {
        public string recipeId;
        public string recipeKind;
        public string role;
        public string targetNodeId;
        public string status;
        public string gate;
        public string gateReason;
        public bool eligibleForReview;
        public bool humanConfirmationRequired;
        public bool promotionEnabled;
        public string validatorHash;
        public string[] sourceCards = Array.Empty<string>();
        public string[] moduleIds = Array.Empty<string>();
        public int moduleBindings;
        public int moduleInstances;
        public int trianglesLod0Estimate;
        public string proposedDestination;
        public string reviewerRole;
        public string confirmationCommand;
        public string confirmationPhrase;
        public string[] requiredEvidence = Array.Empty<string>();
    }

    [DisallowMultipleComponent]
    public sealed class BuildRecipePromotionProtocolLoader : MonoBehaviour
    {
        private const string GeneratedPromotionProtocolPath = "Assets/HapaBlackHorizon/Data/Generated/build_recipe_promotion_protocol.json";

        [SerializeField] private TextAsset promotionProtocolAsset;
        [SerializeField] private string[] promotionProtocolSearchPaths =
        {
            GeneratedPromotionProtocolPath
        };

        public BuildRecipePromotionProtocolDocument CurrentProtocol { get; private set; }
        public string LoadedProtocolPath { get; private set; }
        public bool HasProtocol => CurrentProtocol != null && CurrentProtocol.reviewQueue != null && CurrentProtocol.reviewQueue.Length > 0;
        public bool SafeMode => CurrentProtocol != null && CurrentProtocol.safeMode;
        public bool RequiresHumanConfirmation => CurrentProtocol != null && CurrentProtocol.requiresHumanConfirmation;
        public bool PromotionEnabled => CurrentProtocol != null && CurrentProtocol.promotionEnabled;
        public bool MutationDisabled => CurrentProtocol?.summary?.mutationDisabled ?? false;
        public int ValidRecipeCount => CurrentProtocol?.summary?.validRecipes ?? 0;
        public int ReviewEntryCount => CurrentProtocol?.summary?.reviewEntries ?? CurrentProtocol?.reviewQueue?.Length ?? 0;
        public int PromotionEnabledCount => CurrentProtocol?.summary?.promotionEnabled ?? CountPromotionEnabled(CurrentProtocol);
        public int HumanConfirmationRequiredCount => CurrentProtocol?.summary?.humanConfirmationRequired ?? CountHumanConfirmationRequired(CurrentProtocol);

        public BuildRecipePromotionProtocolDocument LoadProtocol(bool required = false)
        {
            string json = null;
            LoadedProtocolPath = null;

            if (promotionProtocolAsset != null)
            {
                json = promotionProtocolAsset.text;
                LoadedProtocolPath = promotionProtocolAsset.name;
            }
            else
            {
                json = ReadFirstAvailable(out var sourcePath);
                LoadedProtocolPath = sourcePath;
            }

            if (string.IsNullOrWhiteSpace(json))
            {
                CurrentProtocol = null;
                if (required)
                {
                    throw new FileNotFoundException("No build recipe promotion protocol found at " + GeneratedPromotionProtocolPath + ".");
                }

                return null;
            }

            CurrentProtocol = JsonUtility.FromJson<BuildRecipePromotionProtocolDocument>(json);
            Normalize(CurrentProtocol);
            return CurrentProtocol;
        }

        public BuildRecipePromotionReviewEntry FindEntry(string recipeId)
        {
            return CurrentProtocol?.FindEntry(recipeId);
        }

        private string ReadFirstAvailable(out string sourcePath)
        {
            EnsureSearchPaths();
            foreach (var candidate in promotionProtocolSearchPaths)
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
            if (promotionProtocolSearchPaths != null && promotionProtocolSearchPaths.Length > 0)
            {
                return;
            }

            promotionProtocolSearchPaths = new[] { GeneratedPromotionProtocolPath };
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

        private static void Normalize(BuildRecipePromotionProtocolDocument protocol)
        {
            if (protocol == null)
            {
                throw new InvalidDataException("Build recipe promotion protocol JSON could not be parsed.");
            }

            protocol.source ??= new BuildRecipePromotionSource();
            protocol.summary ??= new BuildRecipePromotionSummary();
            protocol.forbiddenUntilConfirmed ??= Array.Empty<string>();
            protocol.reviewQueue ??= Array.Empty<BuildRecipePromotionReviewEntry>();

            for (var i = 0; i < protocol.reviewQueue.Length; i++)
            {
                var entry = protocol.reviewQueue[i] ?? new BuildRecipePromotionReviewEntry();
                protocol.reviewQueue[i] = entry;
                entry.sourceCards ??= Array.Empty<string>();
                entry.moduleIds ??= Array.Empty<string>();
                entry.requiredEvidence ??= Array.Empty<string>();
            }
        }

        private static int CountPromotionEnabled(BuildRecipePromotionProtocolDocument protocol)
        {
            var count = 0;
            var entries = protocol?.reviewQueue ?? Array.Empty<BuildRecipePromotionReviewEntry>();
            for (var i = 0; i < entries.Length; i++)
            {
                if (entries[i] != null && entries[i].promotionEnabled)
                {
                    count++;
                }
            }

            return count;
        }

        private static int CountHumanConfirmationRequired(BuildRecipePromotionProtocolDocument protocol)
        {
            var count = 0;
            var entries = protocol?.reviewQueue ?? Array.Empty<BuildRecipePromotionReviewEntry>();
            for (var i = 0; i < entries.Length; i++)
            {
                if (entries[i] != null && entries[i].humanConfirmationRequired)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
