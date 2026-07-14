using System.Linq;
using Hapa.Arena.Editor;
using Hapa.Arena.Presentation;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Hapa.Arena.Tests.EditMode
{
    public sealed class ArenaPerformanceBudgetEditModeTests
    {
        [Test]
        public void FoundationProfiles_DefineEveryRequiredBudget()
        {
            var asset = AssetDatabase.LoadAssetAtPath<TextAsset>(HapaArenaPerformanceBenchmarkBuilder.BudgetPath);
            Assert.That(asset, Is.Not.Null);
            var envelope = JsonUtility.FromJson<ArenaPerformanceBenchmarkRunner.BudgetEnvelope>(asset.text);
            Assert.That(envelope.schemaVersion, Is.EqualTo("hapa.arena-performance-budgets.v1"));
            Assert.That(envelope.profiles.Select(profile => profile.id), Is.EquivalentTo(new[] { "foundation-minimum-m1-16gb-1080p-low-accessible", "foundation-target-m2pro-32gb-1440p-high" }));
            Assert.That(envelope.profiles.Single(profile=>profile.targetFps==30).width,Is.EqualTo(1920));
            Assert.That(envelope.profiles.Single(profile=>profile.targetFps==60).height,Is.EqualTo(1440));
            foreach (var profile in envelope.profiles)
            {
                Assert.That(profile.hardwareIntent, Does.StartWith("Apple"));
                Assert.That(profile.sampleFrames, Is.GreaterThanOrEqualTo(600));
                Assert.That(profile.budgets.frameP99Ms, Is.GreaterThan(0));
                Assert.That(profile.budgets.cpuP99Ms, Is.GreaterThan(0));
                Assert.That(profile.budgets.gpuP99Ms, Is.GreaterThan(0));
                Assert.That(profile.budgets.gcP99Bytes, Is.GreaterThan(0));
                Assert.That(profile.budgets.rssMaxBytes, Is.GreaterThan(0));
                Assert.That(profile.budgets.loadP99Ms, Is.GreaterThan(0));
                Assert.That(profile.budgets.previewP99Ms, Is.GreaterThan(0));
                Assert.That(profile.budgets.lockP99Ms, Is.GreaterThan(0));
                Assert.That(profile.budgets.revealP99Ms, Is.GreaterThan(0));
                Assert.That(profile.budgets.catchupP99Ms, Is.GreaterThan(0));
                Assert.That(profile.budgets.hitchRatioMax, Is.GreaterThan(0));
            }
        }
    }
}
