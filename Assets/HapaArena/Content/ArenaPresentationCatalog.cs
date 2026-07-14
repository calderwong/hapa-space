using System;
using UnityEngine;

namespace Hapa.Arena.Content
{
    [CreateAssetMenu(menuName = "Hapa/Arena/Presentation Catalog", fileName = "ArenaPresentationCatalog")]
    public sealed class ArenaPresentationCatalog : ScriptableObject
    {
        [Serializable]
        public sealed class Mapping
        {
            public string semanticId = string.Empty;
            public Color color = Color.white;
            public Sprite icon;
            public GameObject prefab;
        }

        [SerializeField] private string catalogVersion = "foundation-v0";
        [SerializeField] private Mapping[] mappings = Array.Empty<Mapping>();

        public string CatalogVersion => catalogVersion;
        public Mapping[] Mappings => mappings;
    }
}
