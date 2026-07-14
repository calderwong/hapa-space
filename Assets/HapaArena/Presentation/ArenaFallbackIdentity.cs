using UnityEngine;

namespace Hapa.Arena.Presentation
{
    [DisallowMultipleComponent]
    public sealed class ArenaFallbackIdentity : MonoBehaviour
    {
        [SerializeField] private string arenaCardId;
        [SerializeField] private string sourceCardId;
        [SerializeField] private string roleOrSilhouette;
        [SerializeField] private string truthStatus;
        public string ArenaCardId => arenaCardId;
        public string SourceCardId => sourceCardId;
        public string RoleOrSilhouette => roleOrSilhouette;
        public string TruthStatus => truthStatus;
        public void Configure(string arenaId,string sourceId,string shape){arenaCardId=arenaId;sourceCardId=sourceId;roleOrSilhouette=shape;truthStatus="generated_internal_same_identity_fallback";}
    }
}
