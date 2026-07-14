using System;
using UnityEngine;

namespace Hapa.Arena.Presentation
{
    public enum ArenaFrontEnvironmentKind { Forge, Artifact, Archive }

    public readonly struct ArenaFrontEnvironmentDescriptor
    {
        public ArenaFrontEnvironmentDescriptor(ArenaFrontEnvironmentKind kind,string silhouetteKey,int moduleCount,float centralClearanceRadius,float maximumInteractiveHeight,string function,string history,string resourceSignature)
        {Kind=kind;SilhouetteKey=silhouetteKey;ModuleCount=moduleCount;CentralClearanceRadius=centralClearanceRadius;MaximumInteractiveHeight=maximumInteractiveHeight;Function=function;History=history;ResourceSignature=resourceSignature;}
        public ArenaFrontEnvironmentKind Kind{get;}public string SilhouetteKey{get;}public int ModuleCount{get;}public float CentralClearanceRadius{get;}public float MaximumInteractiveHeight{get;}public string Function{get;}public string History{get;}public string ResourceSignature{get;}
    }

    /// <summary>Modular, non-authoritative Front landmarks. Geometry stays outside objective contrast envelopes.</summary>
    public static class ArenaFrontEnvironmentKit
    {
        public static ArenaFrontEnvironmentDescriptor Describe(string id)=>id switch
        {
            "forge"=>new(ArenaFrontEnvironmentKind.Forge,"angular-vent-fins",16,2.5f,1.35f,"validate + repair","Anvil pressure reveals repairable defects.","energy"),
            "archive"=>new(ArenaFrontEnvironmentKind.Archive,"layered-memory-stacks",16,2.5f,1.25f,"preserve + return","Append-only memory keeps recovery attributable.","storage"),
            _=>new(ArenaFrontEnvironmentKind.Artifact,"radial-concentric-spokes",16,2.8f,.28f,"observe + decide","The central Artifact remains pressure, not ownership.","compute + bandwidth")
        };

        public static GameObject BuildFront(string id,Transform parent,float z)
        {
            if(parent==null)throw new ArgumentNullException(nameof(parent));var descriptor=Describe(id);var root=new GameObject($"Environment_{id}");root.transform.SetParent(parent,false);var accent=ArenaVisualTheme.Front(id);
            switch(descriptor.Kind)
            {
                case ArenaFrontEnvironmentKind.Forge: BuildForge(root.transform,z,accent);break;
                case ArenaFrontEnvironmentKind.Archive: BuildArchive(root.transform,z,accent);break;
                default:BuildArtifact(root.transform,z,accent);break;
            }
            BuildQuietZones(root.transform,z,accent,descriptor.Kind);BuildBackgroundLife(root.transform,z,accent,descriptor.Kind);return root;
        }

        public static GameObject BuildRotationCorridors(Transform parent)
        {
            var root=new GameObject("RotationCorridors");root.transform.SetParent(parent,false);var material=ArenaVisualTheme.Lit(ArenaVisualTheme.Structure,.28f,.68f);var edge=ArenaVisualTheme.Emissive(ArenaVisualTheme.Edge,ArenaVisualTheme.MaximumEmission(ArenaMaterialRole.Environment));
            foreach(var x in new[]{-6.2f,6.2f})foreach(var z in new[]{-3f,3f})
            {
                Part($"Corridor_{x}_{z}",PrimitiveType.Cube,root.transform,new Vector3(x,-.12f,z),new Vector3(3.6f,.12f,1.05f),material,Quaternion.Euler(0,x*z>0?18f:-18f,0));
                Part($"CorridorEdge_{x}_{z}",PrimitiveType.Cube,root.transform,new Vector3(x,.01f,z),new Vector3(3.1f,.035f,.06f),edge,Quaternion.Euler(0,x*z>0?18f:-18f,0));
            }
            return root;
        }

        private static void BuildForge(Transform root,float z,Color accent)
        {
            var structure=ArenaVisualTheme.Lit(Color.Lerp(ArenaVisualTheme.Structure,accent,.12f),.52f,.58f);var glow=ArenaVisualTheme.Emissive(accent,ArenaVisualTheme.MaximumEmission(ArenaMaterialRole.Environment));
            foreach(var side in new[]{-1f,1f})for(var index=0;index<3;index++)
            {
                var x=side*(6.4f+index*.72f);var localZ=z+(index-1)*.85f;Part($"ForgeFin_{side}_{index}",PrimitiveType.Cube,root,new Vector3(x,.36f,localZ),new Vector3(.36f,.72f,1.15f),structure,Quaternion.Euler(0,side*(18f+index*7f),side*8f));
                Part($"ForgeVent_{side}_{index}",PrimitiveType.Cube,root,new Vector3(x,.78f,localZ),new Vector3(.12f,.06f,.78f),glow,Quaternion.Euler(0,side*(18f+index*7f),0));
            }
        }

        private static void BuildArtifact(Transform root,float z,Color accent)
        {
            var material=ArenaVisualTheme.Emissive(accent,1.15f);const int count=8;for(var index=0;index<count;index++){var angle=index*Mathf.PI*2f/count;var position=new Vector3(Mathf.Cos(angle)*2.85f,.04f,z+Mathf.Sin(angle)*1.55f);Part($"ArtifactRing_{index}",PrimitiveType.Cube,root,position,new Vector3(.62f,.045f,.12f),material,Quaternion.Euler(0,-angle*Mathf.Rad2Deg,0));}
            foreach(var side in new[]{-1f,1f}){Part($"ArtifactSpoke_{side}",PrimitiveType.Cube,root,new Vector3(side*4.3f,.04f,z),new Vector3(2.1f,.04f,.08f),material,Quaternion.identity);Part($"ArtifactLens_{side}",PrimitiveType.Sphere,root,new Vector3(side*5.55f,.25f,z),new Vector3(.36f,.36f,.36f),ArenaVisualTheme.Lit(accent,.15f,.88f),Quaternion.identity);}
        }

        private static void BuildArchive(Transform root,float z,Color accent)
        {
            var structure=ArenaVisualTheme.Lit(Color.Lerp(ArenaVisualTheme.Structure,accent,.1f),.25f,.7f);var glow=ArenaVisualTheme.Emissive(accent,1.2f);foreach(var side in new[]{-1f,1f})for(var level=0;level<3;level++)
            {
                var x=side*(6.4f+level*.68f);var height=.28f+level*.24f;Part($"ArchiveStack_{side}_{level}",PrimitiveType.Cube,root,new Vector3(x,height*.5f,z+(level-1)*.72f),new Vector3(1.05f,height,1.12f),structure,Quaternion.identity);
                Part($"ArchiveIndex_{side}_{level}",PrimitiveType.Cube,root,new Vector3(x,height+.05f,z+(level-1)*.72f),new Vector3(.72f,.045f,.82f),glow,Quaternion.identity);
            }
        }

        private static void BuildQuietZones(Transform root,float z,Color accent,ArenaFrontEnvironmentKind kind)
        {
            foreach(var side in new[]{-1f,1f})Part($"QuietZone_{kind}_{side}",PrimitiveType.Cube,root,new Vector3(side*10.1f,-.05f,z),new Vector3(2.2f,.08f,2.75f),ArenaVisualTheme.Lit(Color.Lerp(ArenaVisualTheme.Deck,accent,.045f),.08f,.55f),Quaternion.identity);
        }

        private static void BuildBackgroundLife(Transform root,float z,Color accent,ArenaFrontEnvironmentKind kind)
        {
            for(var index=0;index<4;index++)
            {
                var side=index<2?-1f:1f;var x=side*(8.4f+(index%2)*.55f);var beacon=Part($"BackgroundLife_{kind}_{index}",PrimitiveType.Sphere,root,new Vector3(x,.48f,z+(index%2==0?-1.25f:1.25f)),new Vector3(.12f,.12f,.12f),ArenaVisualTheme.Emissive(accent,.72f),Quaternion.identity);
                beacon.AddComponent<ArenaSemanticMotion>().Configure(new Vector3(0,.035f,0),new Vector3(0,kind==ArenaFrontEnvironmentKind.Forge?14f:8f,0),kind==ArenaFrontEnvironmentKind.Artifact?.28f:.18f,index*.21f);
            }
        }

        private static GameObject Part(string name,PrimitiveType type,Transform parent,Vector3 position,Vector3 scale,Material material,Quaternion rotation)
        {var value=GameObject.CreatePrimitive(type);value.name=name;value.transform.SetParent(parent,false);value.transform.position=position;value.transform.localScale=scale;value.transform.rotation=rotation;value.GetComponent<Renderer>().sharedMaterial=material;return value;}
    }
}
