using System;
using System.Collections.Generic;
using System.IO;
using Hapa.Arena.Presentation;
using UnityEditor;
using UnityEngine;

namespace Hapa.Arena.Editor
{
    public static class HapaArenaFoundationAudioBuilder
    {
        private const string OutputRoot="Assets/HapaArena/Generated/FoundationAudio";
        private const string CatalogPath=OutputRoot+"/FoundationAudioIdentityCatalog.asset";
        public static void Build()
        {
            var manifestPath=Environment.GetEnvironmentVariable("HAPA_ARENA_AUDIO_MANIFEST");var nodeRoot=Environment.GetEnvironmentVariable("HAPA_ARENA_NODE_ROOT");var reportPath=Environment.GetEnvironmentVariable("HAPA_ARENA_AUDIO_REPORT");if(string.IsNullOrWhiteSpace(manifestPath)||!File.Exists(manifestPath)||string.IsNullOrWhiteSpace(nodeRoot)||string.IsNullOrWhiteSpace(reportPath))throw new InvalidOperationException("Audio manifest, node root, and report environment variables are required.");
            var manifest=JsonUtility.FromJson<Manifest>(File.ReadAllText(manifestPath));if(manifest?.cues==null||manifest.cues.Length==0)throw new InvalidOperationException("Audio manifest contains no cues.");Directory.CreateDirectory(OutputRoot);var imported=new List<string>();
            foreach(var cue in manifest.cues){var source=Path.Combine(nodeRoot,cue.file);var destination=$"{OutputRoot}/{Path.GetFileName(cue.file)}";if(!File.Exists(source))throw new FileNotFoundException("Audio cue missing",source);File.Copy(source,destination,true);imported.Add(destination);}AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            var entries=new List<ArenaAudioIdentityCatalog.Entry>();foreach(var cue in manifest.cues){var path=$"{OutputRoot}/{Path.GetFileName(cue.file)}";var clip=AssetDatabase.LoadAssetAtPath<AudioClip>(path);if(clip==null)throw new InvalidOperationException($"Unity failed to import {path}");entries.Add(new ArenaAudioIdentityCatalog.Entry{id=cue.id,sourceCardId=cue.sourceCardId,group=cue.group,trigger=cue.trigger,caption=cue.caption,loop=cue.loop,cooldownSeconds=cue.cooldownSeconds,clip=clip});}
            var catalog=AssetDatabase.LoadAssetAtPath<ArenaAudioIdentityCatalog>(CatalogPath);if(catalog==null){catalog=ScriptableObject.CreateInstance<ArenaAudioIdentityCatalog>();AssetDatabase.CreateAsset(catalog,CatalogPath);}catalog.Configure(entries);EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();
            var groups=new HashSet<string>();foreach(var cue in manifest.cues)groups.Add(cue.group);var report=new Report{schemaVersion="hapa.arena-unity-audio-build.v1",pass=entries.Count==manifest.cues.Length,audioClips=imported.Count,catalogEntries=entries.Count,groups=groups.Count+1,catalogPath=CatalogPath,manifestPath=manifestPath};Directory.CreateDirectory(Path.GetDirectoryName(reportPath)??".");File.WriteAllText(reportPath,JsonUtility.ToJson(report,true)+Environment.NewLine);
        }
        [Serializable]private sealed class Manifest{public Cue[] cues;}
        [Serializable]private sealed class Cue{public string id;public string sourceCardId;public string group;public string file;public string trigger;public string caption;public bool loop;public float cooldownSeconds;}
        [Serializable]private sealed class Report{public string schemaVersion;public bool pass;public int audioClips;public int catalogEntries;public int groups;public string catalogPath;public string manifestPath;}
    }
}
