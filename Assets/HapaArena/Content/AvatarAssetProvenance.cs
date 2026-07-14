using System;
using UnityEngine;

namespace Hapa.Arena.Content
{
    /// <summary>Runtime-readable lineage for an Arena presentation asset.</summary>
    public sealed class AvatarAssetProvenance : MonoBehaviour
    {
        [SerializeField] private string avatarCardId = string.Empty;
        [SerializeField] private string sourceImageSha256 = string.Empty;
        [SerializeField] private string generatedModelSha256 = string.Empty;
        [SerializeField] private string riggedModelSha256 = string.Empty;
        [SerializeField] private string trellisTaskId = string.Empty;
        [SerializeField] private string truthStatus = "generated-arena-projection";
        [SerializeField] private bool fallbackPresentation;
        [SerializeField] private string fallbackReason = string.Empty;

        public string AvatarCardId => avatarCardId;
        public string SourceImageSha256 => sourceImageSha256;
        public string GeneratedModelSha256 => generatedModelSha256;
        public string RiggedModelSha256 => riggedModelSha256;
        public string TrellisTaskId => trellisTaskId;
        public string TruthStatus => truthStatus;
        public bool FallbackPresentation => fallbackPresentation;
        public string FallbackReason => fallbackReason;

        public void Configure(
            string cardId,
            string sourceHash,
            string generatedHash,
            string riggedHash,
            string taskId,
            bool isFallback,
            string reason = "")
        {
            avatarCardId = cardId ?? throw new ArgumentNullException(nameof(cardId));
            sourceImageSha256 = sourceHash ?? string.Empty;
            generatedModelSha256 = generatedHash ?? string.Empty;
            riggedModelSha256 = riggedHash ?? string.Empty;
            trellisTaskId = taskId ?? string.Empty;
            fallbackPresentation = isFallback;
            fallbackReason = isFallback ? reason ?? string.Empty : string.Empty;
        }
    }
}
