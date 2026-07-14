using System;
using System.IO;
using System.Linq;
using Hapa.Arena.Content;
using Hapa.Arena.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Profiling;

namespace Hapa.Arena.Tests.EditMode
{
    public sealed class ArenaAvatarIntakePilotEditModeTests
    {
        [Serializable]
        private sealed class BudgetEnvelope { public Budget budgets = new(); }

        [Serializable]
        private sealed class Budget
        {
            public long riggedGlbBytesMax;
            public int lod0TrianglesMax;
            public int lod1TrianglesMax;
            public int lod2TrianglesMax;
            public int totalTrianglesMax;
            public int deformBonesMax;
            public int materialSlotsMax;
            public int requiredAnimationClips;
            public long unityEditorResidentBytesMax;
        }

        [Test]
        public void GeneratedPilot_PreservesLineageAndAnimation()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(HapaArenaAvatarPilotBuilder.PrefabPath);
            Assert.That(prefab, Is.Not.Null);
            var provenance = prefab.GetComponent<AvatarAssetProvenance>();
            Assert.That(provenance, Is.Not.Null);
            Assert.That(provenance.AvatarCardId, Is.EqualTo("red-reaper"));
            Assert.That(provenance.FallbackPresentation, Is.False);
            Assert.That(provenance.RiggedModelSha256, Has.Length.EqualTo(64));

            var clips = AssetDatabase.LoadAllAssetsAtPath(HapaArenaAvatarPilotBuilder.ModelPath)
                .OfType<AnimationClip>()
                .Where(clip => !clip.name.StartsWith("__preview__"))
                .ToArray();
            foreach (var required in new[] { "ArenaIdle", "ArenaMove", "ArenaBasicAttack", "ArenaSkill", "ArenaDisableReturn" })
                Assert.That(clips.Any(clip => clip.name.Contains(required)), Is.True, $"Missing required clip {required}.");
            Assert.That(prefab.GetComponentInChildren<Animator>(), Is.Not.Null);
            var hooks = prefab.GetComponent<AvatarPresentationHooks>();
            Assert.That(hooks, Is.Not.Null);
            Assert.That(hooks.SkillVfxOrigin, Is.Not.Null);
            Assert.That(hooks.ScaleReference, Is.Not.Null);
            Assert.That(hooks.VoiceSource, Is.Not.Null);
            Assert.That(prefab.GetComponent<CapsuleCollider>(), Is.Not.Null);
            Assert.That(prefab.GetComponent<LODGroup>(), Is.Not.Null);
            Assert.That(prefab.GetComponent<LODGroup>().GetLODs().Length, Is.EqualTo(3));
            hooks.SetReducedMotion(true);
            Assert.That(hooks.ReducedMotion, Is.True);
        }

        [Test]
        public void FallbackPilot_IsExplicitAndPlayable()
        {
            var fallback = AssetDatabase.LoadAssetAtPath<GameObject>(HapaArenaAvatarPilotBuilder.FallbackPrefabPath);
            Assert.That(fallback, Is.Not.Null);
            var provenance = fallback.GetComponent<AvatarAssetProvenance>();
            Assert.That(provenance, Is.Not.Null);
            Assert.That(provenance.AvatarCardId, Is.EqualTo("red-reaper"));
            Assert.That(provenance.FallbackPresentation, Is.True);
            Assert.That(provenance.FallbackReason, Is.Not.Empty);
            Assert.That(fallback.GetComponentInChildren<Renderer>(), Is.Not.Null);
            Assert.That(fallback.GetComponentInChildren<TextMesh>().text, Does.Contain("FALLBACK"));
            Assert.That(AvatarPresentationResolver.Resolve(null, fallback), Is.SameAs(fallback));
        }

        [Test]
        public void GeneratedPilot_StaysWithinVersionedInternalBudget()
        {
            var budgetAsset = AssetDatabase.LoadAssetAtPath<TextAsset>(HapaArenaAvatarPilotBuilder.BudgetPath);
            Assert.That(budgetAsset, Is.Not.Null);
            var budget = JsonUtility.FromJson<BudgetEnvelope>(budgetAsset.text).budgets;
            var modelAbsolutePath = Path.Combine(Directory.GetParent(Application.dataPath)?.FullName ?? string.Empty, HapaArenaAvatarPilotBuilder.ModelPath);
            Assert.That(new FileInfo(modelAbsolutePath).Length, Is.LessThanOrEqualTo(budget.riggedGlbBytesMax));

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(HapaArenaAvatarPilotBuilder.PrefabPath);
            Assert.That(Profiler.GetRuntimeMemorySizeLong(prefab), Is.LessThanOrEqualTo(budget.unityEditorResidentBytesMax));
            var renderers = prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            int Triangles(string lod) => renderers.Where(renderer => renderer.gameObject.name.Contains(lod))
                .Sum(renderer => renderer.sharedMesh == null ? 0 : renderer.sharedMesh.triangles.Length / 3);
            var lod0 = Triangles("_LOD0");
            var lod1 = Triangles("_LOD1");
            var lod2 = Triangles("_LOD2");
            Assert.That(lod0, Is.LessThanOrEqualTo(budget.lod0TrianglesMax));
            Assert.That(lod1, Is.LessThanOrEqualTo(budget.lod1TrianglesMax));
            Assert.That(lod2, Is.LessThanOrEqualTo(budget.lod2TrianglesMax));
            Assert.That(lod0 + lod1 + lod2, Is.LessThanOrEqualTo(budget.totalTrianglesMax));
            Assert.That(renderers.SelectMany(renderer => renderer.bones).Distinct().Count(), Is.LessThanOrEqualTo(budget.deformBonesMax));
            Assert.That(renderers.SelectMany(renderer => renderer.sharedMaterials).Distinct().Count(), Is.LessThanOrEqualTo(budget.materialSlotsMax));
            var clips = AssetDatabase.LoadAllAssetsAtPath(HapaArenaAvatarPilotBuilder.ModelPath).OfType<AnimationClip>()
                .Count(clip => !clip.name.StartsWith("__preview__"));
            Assert.That(clips, Is.GreaterThanOrEqualTo(budget.requiredAnimationClips));
        }
    }
}
