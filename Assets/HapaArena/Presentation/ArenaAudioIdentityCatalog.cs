using System;
using System.Collections.Generic;
using UnityEngine;

namespace Hapa.Arena.Presentation
{
    [CreateAssetMenu(menuName="Hapa Arena/Foundation Audio Identity Catalog")]
    public sealed class ArenaAudioIdentityCatalog : ScriptableObject
    {
        [Serializable] public sealed class Entry { public string id; public string sourceCardId; public string group; public string trigger; public string caption; public bool loop; public float cooldownSeconds; public AudioClip clip; }
        [SerializeField] private List<Entry> entries=new List<Entry>();
        public IReadOnlyList<Entry> Entries=>entries;
        public void Configure(IEnumerable<Entry> values){entries=new List<Entry>(values);}
        public Entry Find(string id)=>entries.Find(value=>value.id==id);
    }
}
