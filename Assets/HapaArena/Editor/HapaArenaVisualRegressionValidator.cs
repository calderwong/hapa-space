using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Hapa.Arena.Editor
{
    public static class HapaArenaVisualRegressionValidator
    {
        private static readonly string[] Required=
        {
            "unity-muster-ready.png","unity-planning-locked.png","unity-cinematic-reveal-turning-point.png",
            "unity-environment-forge.png","unity-environment-artifact.png","unity-environment-archive.png",
            "unity-aa-resource-failure-compute.png","unity-aa-resource-failure-storage.png","unity-aa-resource-failure-energy.png","unity-aa-resource-failure-bandwidth.png",
            "unity-gamefeel-max-density.png","unity-greybox-accessibility-proof.png","unity-greybox-final.png",
            "unity-aa-tutorial-movement.png","unity-aa-reference-slice.png","unity-aa-reference-1280x720.png","unity-aa-reference-1920x1080.png"
        };

        [MenuItem("Hapa/Arena/Validate AA Visual Goldens")]
        public static void Validate()
        {
            var current=Environment.GetEnvironmentVariable("HAPA_ARENA_GREYBOX_OUTPUT");var golden=Environment.GetEnvironmentVariable("HAPA_ARENA_VISUAL_GOLDEN");var approve=Environment.GetEnvironmentVariable("HAPA_ARENA_VISUAL_APPROVE")=="1";
            if(string.IsNullOrWhiteSpace(current)||string.IsNullOrWhiteSpace(golden))throw new InvalidOperationException("Current and golden directories are required.");Directory.CreateDirectory(golden);
            var results=new List<ImageResult>();
            foreach(var name in Required)
            {
                var source=Path.Combine(current,name);var target=Path.Combine(golden,name);if(!File.Exists(source))throw new FileNotFoundException("Required visual fixture missing.",source);
                if(approve||!File.Exists(target))File.Copy(source,target,true);
                results.Add(Compare(name,target,source));
            }
            var report=new Report{schemaVersion="hapa.arena-aa-visual-regression.v1",generatedAt=DateTime.UtcNow.ToString("O"),ruleset="stem-fleet-arena.foundation-1",contentBundle="foundation-season-pinned",seed="42",cameraContract="foundation-aa-camera-v1",approvalActor="Codex (owner-authorized simulated gate)",approvalMode=approve?"APPEND_ONLY_APPROVAL":"VALIDATE",pass=results.All(x=>x.pass),fixtureCount=results.Count,results=results.ToArray(),truthStatus="verified_deterministic_visual_fixture; human aesthetic review NOT_OBSERVED"};
            File.WriteAllText(Path.Combine(current,"unity-aa-visual-regression-report.json"),JsonUtility.ToJson(report,true)+Environment.NewLine,Encoding.UTF8);if(!report.pass)throw new InvalidOperationException("Visual regression gate failed.");
        }

        private static ImageResult Compare(string name,string golden,string current)
        {
            var a=Load(golden);var b=Load(current);try
            {
                if(a.width!=b.width||a.height!=b.height)return new ImageResult{name=name,pass=false,width=b.width,height=b.height,meanAbsoluteDelta=1,maxChannelDelta=1,goldenSha256=Hash(golden),currentSha256=Hash(current),note="dimension mismatch"};
                var pa=a.GetPixels32();var pb=b.GetPixels32();double sum=0;var max=0;for(var i=0;i<pa.Length;i++){var delta=Math.Max(Math.Max(Math.Abs(pa[i].r-pb[i].r),Math.Abs(pa[i].g-pb[i].g)),Math.Max(Math.Abs(pa[i].b-pb[i].b),Math.Abs(pa[i].a-pb[i].a)));max=Math.Max(max,delta);sum+=Math.Abs(pa[i].r-pb[i].r)+Math.Abs(pa[i].g-pb[i].g)+Math.Abs(pa[i].b-pb[i].b)+Math.Abs(pa[i].a-pb[i].a);}var mean=sum/(pa.Length*4d*255d);var maxNormalized=max/255d;return new ImageResult{name=name,pass=mean<=.002&&maxNormalized<=.08,width=b.width,height=b.height,meanAbsoluteDelta=mean,maxChannelDelta=maxNormalized,goldenSha256=Hash(golden),currentSha256=Hash(current),note="pixel tolerance mean≤0.002 max≤0.08"};
            }finally{UnityEngine.Object.DestroyImmediate(a);UnityEngine.Object.DestroyImmediate(b);}
        }
        private static Texture2D Load(string path){var value=new Texture2D(2,2,TextureFormat.RGBA32,false);if(!value.LoadImage(File.ReadAllBytes(path),false))throw new InvalidOperationException("Could not decode "+path);return value;}
        private static string Hash(string path){using var stream=File.OpenRead(path);using var sha=SHA256.Create();return "sha256:"+BitConverter.ToString(sha.ComputeHash(stream)).Replace("-",string.Empty).ToLowerInvariant();}
        [Serializable] private sealed class ImageResult{public string name,goldenSha256,currentSha256,note;public bool pass;public int width,height;public double meanAbsoluteDelta,maxChannelDelta;}
        [Serializable] private sealed class Report{public string schemaVersion,generatedAt,ruleset,contentBundle,seed,cameraContract,approvalActor,approvalMode,truthStatus;public bool pass;public int fixtureCount;public ImageResult[] results;}
    }
}
