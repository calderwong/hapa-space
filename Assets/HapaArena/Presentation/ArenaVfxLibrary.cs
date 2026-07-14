using System;
using System.Collections.Generic;
using UnityEngine;

namespace Hapa.Arena.Presentation
{
    public enum ArenaVfxFamily { Compute, Storage, Energy, Bandwidth, Target, Movement, Impact, Shield, Scan, Validate, Archive, Jam, Route, Formation, Objective, Guardpost, CoreBreach }
    public enum ArenaVfxQuality { Low, Medium, High }

    public readonly struct ArenaVfxDescriptor
    {
        public readonly ArenaVfxFamily Family; public readonly string Glyph,Shape,LearningHook; public readonly Color Color; public readonly int LowCount,MediumCount,HighCount; public readonly bool RequiresGeometryTelegraph;
        public ArenaVfxDescriptor(ArenaVfxFamily family,string glyph,string shape,string hook,Color color,int low,int medium,int high,bool requiresGeometry=true)
        {Family=family;Glyph=glyph;Shape=shape;LearningHook=hook;Color=color;LowCount=low;MediumCount=medium;HighCount=high;RequiresGeometryTelegraph=requiresGeometry;}
        public int ParticleBudget(ArenaVfxQuality quality)=>quality==ArenaVfxQuality.Low?LowCount:quality==ArenaVfxQuality.Medium?MediumCount:HighCount;
    }

    /// <summary>Bounded semantic VFX descriptors and a tiny presentation-only pool.</summary>
    public static class ArenaVfxLibrary
    {
        private static readonly Dictionary<ArenaVfxFamily,ArenaVfxDescriptor> Map=new()
        {
            {ArenaVfxFamily.Compute,new(ArenaVfxFamily.Compute,"C","hex lattice","Compute lets the fleet think.",ArenaVisualTheme.Resource(ArenaResourceKind.Compute),4,10,18)},
            {ArenaVfxFamily.Storage,new(ArenaVfxFamily.Storage,"S","stacked archive","Storage lets the fleet remember and return.",ArenaVisualTheme.Resource(ArenaResourceKind.Storage),4,10,16)},
            {ArenaVfxFamily.Energy,new(ArenaVfxFamily.Energy,"E","radial pulse","Energy lets the fleet act.",ArenaVisualTheme.Resource(ArenaResourceKind.Energy),5,12,22)},
            {ArenaVfxFamily.Bandwidth,new(ArenaVfxFamily.Bandwidth,"B","linked signal","Bandwidth lets the fleet coordinate.",ArenaVisualTheme.Resource(ArenaResourceKind.Bandwidth),4,9,16)},
            {ArenaVfxFamily.Target,new(ArenaVfxFamily.Target,"!","ring","Target shape remains visible without particles.",ArenaVisualTheme.Danger,0,4,8)},
            {ArenaVfxFamily.Movement,new(ArenaVfxFamily.Movement,"→","trail","Movement preserves its committed path.",ArenaVisualTheme.TeamA,2,7,12)},
            {ArenaVfxFamily.Impact,new(ArenaVfxFamily.Impact,"×","burst","Impact emphasizes one authoritative consequence.",ArenaVisualTheme.Warning,4,12,24)},
            {ArenaVfxFamily.Shield,new(ArenaVfxFamily.Shield,"◇","shell","Protection is visible before damage resolves.",ArenaVisualTheme.Confirmed,3,9,15)},
            {ArenaVfxFamily.Scan,new(ArenaVfxFamily.Scan,"⌁","sweep","Observability reduces uncertainty before action.",ArenaVisualTheme.Archive,3,8,14)},
            {ArenaVfxFamily.Validate,new(ArenaVfxFamily.Validate,"✓","bracket","Validation makes acceptance and rejection explicit.",ArenaVisualTheme.Confirmed,2,7,12)},
            {ArenaVfxFamily.Archive,new(ArenaVfxFamily.Archive,"▤","layers","Recovery preserves verified history.",ArenaVisualTheme.Archive,3,8,14)},
            {ArenaVfxFamily.Jam,new(ArenaVfxFamily.Jam,"≋","broken wave","Jamming disrupts command without hiding local state.",ArenaVisualTheme.Danger,3,9,16)},
            {ArenaVfxFamily.Route,new(ArenaVfxFamily.Route,"↗","linked path","Routing keeps origin and destination inspectable.",ArenaVisualTheme.TeamA,2,7,12)},
            {ArenaVfxFamily.Formation,new(ArenaVfxFamily.Formation,"△","formation ghost","Formation changes preview behavior before movement.",ArenaVisualTheme.Artifact,2,6,10)},
            {ArenaVfxFamily.Objective,new(ArenaVfxFamily.Objective,"◎","capture ring","Objective control remains readable under spectacle.",ArenaVisualTheme.Artifact,4,10,18)},
            {ArenaVfxFamily.Guardpost,new(ArenaVfxFamily.Guardpost,"G","state bands","Structure state uses geometry, label, and light.",ArenaVisualTheme.Warning,2,8,14)},
            {ArenaVfxFamily.CoreBreach,new(ArenaVfxFamily.CoreBreach,"CORE","concentric fracture","Core breach is decisive but never obscures the board.",ArenaVisualTheme.Danger,8,20,36)}
        };
        public static ArenaVfxDescriptor Describe(ArenaVfxFamily family)=>Map[family];
        public static int FamilyCount=>Map.Count;
    }

    [DisallowMultipleComponent]
    public sealed class ArenaVfxPool:MonoBehaviour
    {
        [SerializeField] private ArenaVfxQuality quality=ArenaVfxQuality.High;
        [SerializeField] private bool reducedEffects;
        private readonly Queue<GameObject> available=new(); private readonly HashSet<GameObject> active=new();
        public int ActiveCount=>active.Count; public int AvailableCount=>available.Count;
        public void Configure(ArenaVfxQuality tier,bool reduce){quality=tier;reducedEffects=reduce;}
        public GameObject Acquire(ArenaVfxFamily family,Vector3 position)
        {
            var go=available.Count>0?available.Dequeue():GameObject.CreatePrimitive(PrimitiveType.Quad);go.name="VFX_"+family;go.transform.SetParent(transform,false);go.transform.position=position;go.transform.localScale=Vector3.one*(reducedEffects?.35f:.55f);go.GetComponent<Renderer>().sharedMaterial=ArenaVisualTheme.Emissive(ArenaVfxLibrary.Describe(family).Color,reducedEffects?.7f:1.8f);go.SetActive(true);active.Add(go);return go;
        }
        public void Release(GameObject go){if(go==null||!active.Remove(go))return;go.SetActive(false);available.Enqueue(go);}
    }
}
