using System;
using System.Collections.Generic;
using System.IO;
using Hapa.Arena.Presentation;
using UnityEditor;
using UnityEngine;

namespace Hapa.Arena.Editor
{
    public static class HapaArenaFoundationFallbackPrefabBuilder
    {
        private const string OutputRoot="Assets/HapaArena/Generated/FoundationFallbacks";
        public static void Build()
        {
            var manifestPath=Environment.GetEnvironmentVariable("HAPA_ARENA_EMBODIMENT_MANIFEST");var reportPath=Environment.GetEnvironmentVariable("HAPA_ARENA_EMBODIMENT_PREFAB_REPORT");
            if(string.IsNullOrWhiteSpace(manifestPath)||!File.Exists(manifestPath))throw new InvalidOperationException("HAPA_ARENA_EMBODIMENT_MANIFEST must name the generated manifest.");
            if(string.IsNullOrWhiteSpace(reportPath))throw new InvalidOperationException("HAPA_ARENA_EMBODIMENT_PREFAB_REPORT is required.");
            var manifest=JsonUtility.FromJson<Manifest>(File.ReadAllText(manifestPath));if(manifest?.avatarEmbodiments==null||manifest.shipEmbodiments==null)throw new InvalidOperationException("Foundation embodiment manifest is incomplete.");
            Directory.CreateDirectory(OutputRoot);var paths=new List<string>();
            foreach(var avatar in manifest.avatarEmbodiments)paths.Add(BuildPrefab(avatar.arenaAvatarCardId,avatar.sourceCardId,avatar.role,AvatarPrimitive(avatar.role),AvatarScale(avatar.role)));
            foreach(var ship in manifest.shipEmbodiments)paths.Add(BuildPrefab(ship.arenaShipCardId,ship.sourceCardId,ship.stableSilhouette,ShipPrimitive(ship.stableSilhouette),ShipScale(ship.stableSilhouette)));
            AssetDatabase.SaveAssets();AssetDatabase.Refresh();
            var report=new Report{schemaVersion="hapa.arena-unity-fallback-prefab-build.v1",pass=paths.Count==manifest.avatarEmbodiments.Length+manifest.shipEmbodiments.Length,prefabCount=paths.Count,avatarPrefabs=manifest.avatarEmbodiments.Length,shipPrefabs=manifest.shipEmbodiments.Length,derived_event_renderer_only=true,sourceManifest=manifestPath,paths=paths.ToArray()};Directory.CreateDirectory(Path.GetDirectoryName(reportPath)??".");File.WriteAllText(reportPath,JsonUtility.ToJson(report,true)+Environment.NewLine);
        }
        private static string BuildPrefab(string arenaId,string sourceId,string shape,PrimitiveType primitive,Vector3 scale){var go=GameObject.CreatePrimitive(primitive);go.name=Safe(arenaId);go.transform.localScale=scale;var collider=go.GetComponent<Collider>();if(collider!=null)UnityEngine.Object.DestroyImmediate(collider);go.AddComponent<ArenaFallbackIdentity>().Configure(arenaId,sourceId,shape);var path=$"{OutputRoot}/{Safe(arenaId)}.prefab";PrefabUtility.SaveAsPrefabAsset(go,path);UnityEngine.Object.DestroyImmediate(go);return path;}
        private static PrimitiveType AvatarPrimitive(string role)=>role switch{"vanguard"=>PrimitiveType.Cube,"controller"=>PrimitiveType.Cylinder,"carry"=>PrimitiveType.Cube,"support"=>PrimitiveType.Capsule,_=>PrimitiveType.Sphere};
        private static Vector3 AvatarScale(string role)=>role switch{"vanguard"=>new Vector3(1.3f,1.4f,1.1f),"controller"=>new Vector3(.75f,2f,.75f),"carry"=>new Vector3(.7f,1.9f,.9f),"support"=>new Vector3(1.05f,1.55f,1.05f),_=>new Vector3(.95f,1.05f,.95f)};
        private static PrimitiveType ShipPrimitive(string shape){var value=Stable(shape)%3;return value==0?PrimitiveType.Cube:value==1?PrimitiveType.Sphere:PrimitiveType.Cylinder;}
        private static Vector3 ShipScale(string shape){var value=Stable(shape);return new Vector3(.45f+(value%5)*.06f,.22f+(value%3)*.06f,.7f+(value%7)*.05f);}
        private static int Stable(string value){unchecked{var hash=17;foreach(var character in value??string.Empty)hash=hash*31+character;return Math.Abs(hash);}}
        private static string Safe(string value){foreach(var character in Path.GetInvalidFileNameChars())value=value.Replace(character,'_');return value.Replace(':','_').Replace('/','_');}
        [Serializable]private sealed class Manifest{public Avatar[] avatarEmbodiments;public Ship[] shipEmbodiments;}
        [Serializable]private sealed class Avatar{public string arenaAvatarCardId;public string sourceCardId;public string role;}
        [Serializable]private sealed class Ship{public string arenaShipCardId;public string sourceCardId;public string stableSilhouette;}
        [Serializable]private sealed class Report{public string schemaVersion;public bool pass;public int prefabCount;public int avatarPrefabs;public int shipPrefabs;public bool derived_event_renderer_only;public string sourceManifest;public string[] paths;}
    }
}
