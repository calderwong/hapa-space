using System;
using System.Linq;
using Hapa.Arena.Editor;
using Hapa.Arena.Presentation;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Hapa.Arena.Tests.EditMode
{
    public sealed class ArenaVisualFoundationTests
    {
        [Test]
        public void SemanticColors_DoNotCollapseTeamFrontAndWarningMeaning()
        {
            Assert.That(ColorDistance(ArenaVisualTheme.TeamA,ArenaVisualTheme.TeamB),Is.GreaterThan(.75f));
            Assert.That(ColorDistance(ArenaVisualTheme.Forge,ArenaVisualTheme.Archive),Is.GreaterThan(.75f));
            Assert.That(ColorDistance(ArenaVisualTheme.Warning,ArenaVisualTheme.Danger),Is.GreaterThan(.45f));
        }

        [Test]
        public void AccessiblePalettes_PreserveDistinctTeamIdentity()
        {
            foreach(var mode in new[]{ArenaPaletteMode.Standard,ArenaPaletteMode.HighContrast,ArenaPaletteMode.ColorVisionSafe})
                Assert.That(ColorDistance(ArenaVisualTheme.Team("A",mode),ArenaVisualTheme.Team("B",mode)),Is.GreaterThan(.65f),mode.ToString());
        }

        [Test]
        public void ResourceAndStateTokens_HaveStableNonColorLabels()
        {
            Assert.That(ArenaVisualTheme.Resource(ArenaResourceKind.Compute),Is.Not.EqualTo(ArenaVisualTheme.Resource(ArenaResourceKind.Energy)));
            Assert.That(ArenaVisualTheme.StateGlyph(ArenaStateKind.Preview),Is.EqualTo("···"));
            Assert.That(ArenaVisualTheme.StateGlyph(ArenaStateKind.Locked),Is.EqualTo("LOCK"));
            Assert.That(ArenaVisualTheme.StateGlyph(ArenaStateKind.Disabled),Is.EqualTo("×"));
        }

        [Test]
        public void TelegraphKinds_HaveUniqueReadableContracts()
        {
            var preview=ArenaTelegraphLanguage.Describe(ArenaTelegraphKind.MovementPreview);
            var locked=ArenaTelegraphLanguage.Describe(ArenaTelegraphKind.CommittedPath);
            var danger=ArenaTelegraphLanguage.Describe(ArenaTelegraphKind.AreaDanger);
            Assert.That(preview.Pattern,Is.Not.EqualTo(locked.Pattern));
            Assert.That(danger.Critical,Is.True);
            Assert.That(danger.Layer,Is.GreaterThanOrEqualTo(preview.Layer));
            Assert.That(locked.Glyph,Is.EqualTo("LOCK"));
        }

        [Test]
        public void TelegraphLine_UsesPatternAndReducedEffectsWithoutAuthorityHooks()
        {
            var go=new GameObject("TelegraphTest");
            try
            {
                var line=go.AddComponent<LineRenderer>();
                var descriptor=ArenaTelegraphLanguage.ConfigureLine(line,ArenaTelegraphKind.ResourceFailure,"B",ArenaPaletteMode.ColorVisionSafe,true);
                Assert.That(line.sharedMaterial,Is.Not.Null);
                Assert.That(line.textureMode,Is.EqualTo(LineTextureMode.Tile));
                Assert.That(descriptor.Glyph,Is.EqualTo("R!"));
                Assert.That(descriptor.Critical,Is.True);
            }
            finally{Object.DestroyImmediate(go);}
        }

        [Test]
        public void FoundationHud_PreservesAtLeastFortyFivePercentTacticalCenter()
        {
            var ratio=ArenaHudLayoutController.CalculateProtectedCenterRatio(1600f,430f,380f,24f);
            Assert.That(ratio,Is.GreaterThanOrEqualTo(ArenaHudLayoutController.MinimumProtectedCenterRatio));
            Assert.That(ratio,Is.EqualTo(.47875f).Within(.0001f));
        }

        [Test]
        public void CameraGrammar_ProvidesSixSafeOrientationPresets()
        {
            foreach(ArenaCameraRig rig in Enum.GetValues(typeof(ArenaCameraRig)))
            {
                var pose=ArenaCameraDirector.Pose(rig,"forge");
                Assert.That(pose.FieldOfView,Is.InRange(35f,50f),rig.ToString());
                Assert.That(pose.Euler.z,Is.EqualTo(0f),rig.ToString());
                Assert.That(pose.DurationSeconds,Is.InRange(.4f,.7f),rig.ToString());
            }
        }

        [Test]
        public void CameraDirector_ReducedMotionUsesImmediateStablePose()
        {
            var root=new GameObject("CameraDirectorTest");var cameraObject=new GameObject("Camera");
            try
            {
                cameraObject.transform.SetParent(root.transform);var camera=cameraObject.AddComponent<Camera>();var director=root.AddComponent<ArenaCameraDirector>();director.Configure(camera);director.SetReducedMotion(true);director.SelectRig(ArenaCameraRig.FrontFocus,"archive");
                var expected=ArenaCameraDirector.Pose(ArenaCameraRig.FrontFocus,"archive");
                Assert.That(director.IsTransitioning,Is.False);
                Assert.That(camera.transform.position,Is.EqualTo(expected.Position));
                Assert.That(camera.fieldOfView,Is.EqualTo(expected.FieldOfView));
            }
            finally{Object.DestroyImmediate(root);}
        }

        [Test]
        public void MaterialLibrary_CachesSharedVariantsAndBoundsEmission()
        {
            var first=ArenaVisualTheme.Lit(ArenaVisualTheme.TeamA,.36f,.7f);var second=ArenaVisualTheme.Lit(ArenaVisualTheme.TeamA,.36f,.7f);
            Assert.That(second,Is.SameAs(first));
            Assert.That(ArenaVisualTheme.MaximumEmission(ArenaMaterialRole.Environment),Is.LessThan(ArenaVisualTheme.MaximumEmission(ArenaMaterialRole.Ship)));
            Assert.That(ArenaVisualTheme.MaximumEmission(ArenaMaterialRole.Danger),Is.LessThanOrEqualTo(3f));
        }

        [Test]
        public void LightingQuality_DegradesDecorationBeforeReadability()
        {
            var low=ArenaLightingRig.Profile(ArenaLightingQuality.Low);var medium=ArenaLightingRig.Profile(ArenaLightingQuality.Medium);var high=ArenaLightingRig.Profile(ArenaLightingQuality.High);
            Assert.That(low.x,Is.GreaterThan(0f));
            Assert.That(low.y,Is.EqualTo(0f));
            Assert.That(medium.y,Is.GreaterThan(low.y));
            Assert.That(high.z,Is.GreaterThan(medium.z));
            Assert.That(high.w,Is.GreaterThan(medium.w));
        }

        [Test]
        public void AvatarProxyRoles_HaveFiveDistinctSilhouetteProfiles()
        {
            var profiles=new System.Collections.Generic.HashSet<string>();foreach(ArenaAvatarRole role in Enum.GetValues(typeof(ArenaAvatarRole)))profiles.Add(ArenaAvatarProxyIdentity.Profile(role));
            Assert.That(profiles.Count,Is.EqualTo(5));
        }

        [Test]
        public void ShipProxyClasses_HaveThreeDistinctSilhouetteProfiles()
        {
            var profiles=new System.Collections.Generic.HashSet<string>();foreach(ArenaShipClass role in Enum.GetValues(typeof(ArenaShipClass)))profiles.Add(ArenaShipProxyIdentity.Profile(role));
            Assert.That(profiles.Count,Is.EqualTo(3));
        }

        [Test]
        public void MusterCards_ExposeIdentityStemKitReadinessAndStatusWithoutBlanks()
        {
            HapaArenaGreyboxBuilder.CreateScene();var panel=Object.FindFirstObjectByType<ArenaMusterPanel>(FindObjectsInactive.Include);
            for(var index=0;index<5;index++)
            {
                var summary=panel.CardSummary(index);
                Assert.That(summary,Does.Contain("STEM"));Assert.That(summary,Does.Contain("2 SHIPS"));Assert.That(summary,Does.Contain("3 SKILLS"));Assert.That(summary,Does.Contain("PROTOCOL READY"));Assert.That(summary,Does.Contain("SCAFFOLD"));
            }
        }

        [Test]
        public void WorldStatusDensity_PreservesCriticalMeaningAndCollapsesOverflow()
        {
            var states=new[]{ArenaWorldStatusKind.Identity,ArenaWorldStatusKind.Selected,ArenaWorldStatusKind.Targeted,ArenaWorldStatusKind.ResourceStarved,ArenaWorldStatusKind.SponsorLinked};
            var overview=ArenaWorldStatusPresenter.Compose("avatar-2",states,ArenaWorldStatusDensity.Overview);var focus=ArenaWorldStatusPresenter.Compose("avatar-2",states,ArenaWorldStatusDensity.Focus);var maximum=ArenaWorldStatusPresenter.Compose("avatar-2",states,ArenaWorldStatusDensity.Maximum);
            Assert.That(overview,Does.Contain("TARGETED"));Assert.That(overview,Does.Contain("STARVED"));Assert.That(focus,Does.Contain("avatar-2"));Assert.That(focus,Does.Contain("SPONSOR"));Assert.That(maximum,Does.Contain("+"));Assert.That(maximum,Does.Not.Contain("SPONSOR"));
        }

        [Test]
        public void PostProcessingTiers_AreRestrainedAndNeverUseDepthOfField()
        {
            var low=ArenaPostProcessRig.Settings(ArenaPostProcessQuality.Low);var medium=ArenaPostProcessRig.Settings(ArenaPostProcessQuality.Medium);var high=ArenaPostProcessRig.Settings(ArenaPostProcessQuality.High);
            Assert.That(low.x,Is.EqualTo(0f));Assert.That(medium.x,Is.LessThan(high.x));Assert.That(high.x,Is.LessThanOrEqualTo(.22f));Assert.That(high.y,Is.GreaterThanOrEqualTo(1.15f));Assert.That(high.w,Is.LessThanOrEqualTo(.11f));
            var go=new GameObject("PostProcessTest");try{Assert.That(go.AddComponent<ArenaPostProcessRig>().UsesDepthOfField,Is.False);}finally{Object.DestroyImmediate(go);}
        }

        [Test]
        public void FrontEnvironmentKit_IsSilhouetteDistinctAndObjectiveSafe()
        {
            var forge=ArenaFrontEnvironmentKit.Describe("forge");var artifact=ArenaFrontEnvironmentKit.Describe("artifact");var archive=ArenaFrontEnvironmentKit.Describe("archive");
            Assert.That(new[]{forge.SilhouetteKey,artifact.SilhouetteKey,archive.SilhouetteKey}.Distinct().Count(),Is.EqualTo(3));
            foreach(var descriptor in new[]{forge,artifact,archive}){Assert.That(descriptor.ModuleCount,Is.GreaterThanOrEqualTo(10));Assert.That(descriptor.CentralClearanceRadius,Is.GreaterThanOrEqualTo(2.5f));Assert.That(descriptor.MaximumInteractiveHeight,Is.LessThanOrEqualTo(1.35f));}
        }

        [Test]
        public void SemanticMotion_HasACompleteReducedMotionFallback()
        {
            var go=new GameObject("SemanticMotionTest");
            try
            {
                var motion=go.AddComponent<ArenaSemanticMotion>();
                motion.Configure(new Vector3(0,.2f,0),new Vector3(0,30,0),1f,.25f);
                motion.SetReducedMotion(true);
                Assert.That(motion.ReducedMotion,Is.True);
                Assert.That(go.transform.localPosition,Is.EqualTo(Vector3.zero));
            }
            finally { Object.DestroyImmediate(go); }
        }

        [Test]
        public void SemanticMotion_CoversEveryPlayerFacingIntentWithoutAuthorityDelay()
        {
            foreach(ArenaMotionIntent intent in Enum.GetValues(typeof(ArenaMotionIntent)))
            {
                var descriptor=ArenaSemanticMotion.Describe(intent);
                Assert.That(descriptor.Duration,Is.InRange(.1f,.5f),intent.ToString());
                Assert.That(descriptor.ReducedMotionBehavior,Is.Not.Empty,intent.ToString());
                Assert.That(descriptor.CompletionState,Is.Not.Empty,intent.ToString());
            }
        }

        [Test]
        public void VfxLibrary_CoversSemanticFamiliesWithBoundedQualityTiers()
        {
            Assert.That(ArenaVfxLibrary.FamilyCount,Is.EqualTo(Enum.GetValues(typeof(ArenaVfxFamily)).Length));
            foreach(ArenaVfxFamily family in Enum.GetValues(typeof(ArenaVfxFamily)))
            {
                var descriptor=ArenaVfxLibrary.Describe(family);
                Assert.That(descriptor.Glyph,Is.Not.Empty);Assert.That(descriptor.Shape,Is.Not.Empty);Assert.That(descriptor.LearningHook,Is.Not.Empty);
                Assert.That(descriptor.ParticleBudget(ArenaVfxQuality.Low),Is.LessThanOrEqualTo(descriptor.ParticleBudget(ArenaVfxQuality.Medium)));
                Assert.That(descriptor.ParticleBudget(ArenaVfxQuality.Medium),Is.LessThanOrEqualTo(descriptor.ParticleBudget(ArenaVfxQuality.High)));
                Assert.That(descriptor.ParticleBudget(ArenaVfxQuality.High),Is.LessThanOrEqualTo(36));Assert.That(descriptor.RequiresGeometryTelegraph,Is.True);
            }
        }

        [Test]
        public void VfxPool_ReusesEffectsAndLowEffectsKeepsGeometry()
        {
            var root=new GameObject("VfxPoolTest");try{var pool=root.AddComponent<ArenaVfxPool>();pool.Configure(ArenaVfxQuality.Low,true);var first=pool.Acquire(ArenaVfxFamily.Scan,Vector3.zero);pool.Release(first);var second=pool.Acquire(ArenaVfxFamily.Impact,Vector3.one);Assert.That(second,Is.SameAs(first));Assert.That(pool.ActiveCount,Is.EqualTo(1));Assert.That(second.activeSelf,Is.True);}finally{Object.DestroyImmediate(root);}
        }

        [Test]
        public void FoundationPresentationCatalog_ContainsDistinctSourcedRosterAndFleet()
        {
            Assert.That(ArenaFoundationPresentationCatalog.IsValid(out var reason),Is.True,reason);
            Assert.That(ArenaFoundationPresentationCatalog.Avatars.Count,Is.EqualTo(15));Assert.That(ArenaFoundationPresentationCatalog.Ships.Count,Is.EqualTo(30));
            Assert.That(ArenaFoundationPresentationCatalog.Avatars.Select(x=>x.Role).Distinct().Count(),Is.EqualTo(5));
            Assert.That(ArenaFoundationPresentationCatalog.Ships.Select(x=>x.Silhouette).Distinct().Count(),Is.GreaterThanOrEqualTo(10));
            Assert.That(ArenaFoundationPresentationCatalog.Ships.All(x=>x.Compute>=1&&x.Storage>=1&&x.Energy>=1&&x.Bandwidth>=0),Is.True);
        }

        [Test]
        public void FrontEnvironments_CommunicateFunctionHistoryAndResourceIdentity()
        {
            foreach(var id in new[]{"forge","artifact","archive"})
            {
                var descriptor=ArenaFrontEnvironmentKit.Describe(id);Assert.That(descriptor.Function,Is.Not.Empty);Assert.That(descriptor.History,Is.Not.Empty);Assert.That(descriptor.ResourceSignature,Is.Not.Empty);Assert.That(descriptor.ModuleCount,Is.GreaterThanOrEqualTo(16));
            }
        }

        [Test]
        public void UiArtSystem_CoversEveryPrimarySurfaceAndCanonBadge()
        {
            foreach(ArenaUISurface surface in Enum.GetValues(typeof(ArenaUISurface))){var style=ArenaUIArtSystem.Describe(surface);Assert.That(style.Body,Is.GreaterThanOrEqualTo(ArenaUIArtSystem.MinimumBodyPixels));Assert.That(style.Icon,Is.Not.Empty);Assert.That(style.LayoutRule,Does.Contain("responsive"));}
            foreach(ArenaCanonBadge badge in Enum.GetValues(typeof(ArenaCanonBadge)))Assert.That(ArenaUIArtSystem.CanonLabel(badge),Is.Not.EqualTo("UNKNOWN"));
        }

        [Test]
        public void RevealChoreography_IsBoundedSkippableAndReducedMotionComplete()
        {
            var total=0f;foreach(ArenaRevealPhase phase in Enum.GetValues(typeof(ArenaRevealPhase))){var descriptor=ArenaRevealChoreography.Describe(phase);total+=descriptor.Duration;Assert.That(descriptor.Skippable,Is.True);Assert.That(descriptor.Visual,Is.Not.Empty);Assert.That(descriptor.ReducedMotion,Is.Not.Empty);}Assert.That(total,Is.EqualTo(ArenaRevealChoreography.FoundationDuration).Within(.001f));
        }

        [Test]
        public void FormationChoreography_HasSixDistinctSeparatedPoseContracts()
        {
            var shapes=new System.Collections.Generic.HashSet<string>();foreach(ArenaFormationKind kind in Enum.GetValues(typeof(ArenaFormationKind))){var descriptor=ArenaFormationChoreography.Describe(kind);shapes.Add(descriptor.Shape);Assert.That(descriptor.Offsets.Length,Is.EqualTo(3));Assert.That(descriptor.Targeting,Is.Not.Empty);Assert.That(descriptor.ResourceFeedback,Is.Not.Empty);Assert.That(descriptor.FailureFeedback,Is.Not.Empty);Assert.That(Vector3.Distance(descriptor.Offsets[0],descriptor.Offsets[1]),Is.GreaterThan(.45f));}Assert.That(shapes.Count,Is.EqualTo(6));
        }

        [Test]
        public void SponsorBeats_AlwaysCommunicatePersistenceAndNeverBlockInput()
        {
            foreach(ArenaSponsorBeat beat in Enum.GetValues(typeof(ArenaSponsorBeat))){var descriptor=ArenaSponsorChoreography.Describe(beat);Assert.That(descriptor.Interruptible,Is.True);Assert.That(descriptor.MaximumSeconds,Is.LessThanOrEqualTo(.5f));Assert.That(descriptor.Caption,Is.Not.Empty);Assert.That(descriptor.RecoveryMeaning,Does.Contain("persist"));}
        }

        [Test]
        public void AudioVisualSync_CoversEveryCriticalEventWithCaptionAndBus()
        {
            foreach(ArenaAudioVisualEvent value in Enum.GetValues(typeof(ArenaAudioVisualEvent))){var descriptor=ArenaAudioVisualSync.Describe(value);Assert.That(descriptor.Visual,Is.Not.Empty);Assert.That(descriptor.Cue,Does.StartWith("audio:"));Assert.That(descriptor.Caption,Is.Not.Empty);Assert.That(descriptor.Bus,Is.EqualTo("gameplay"));Assert.That(descriptor.OffsetSeconds,Is.EqualTo(0f));}
            Assert.That(ArenaAudioVisualSync.Describe(ArenaAudioVisualEvent.TurningPoint).DuckDb,Is.EqualTo(-9f));
        }

        [Test]
        public void AccessibilitySafeDefault_CoversMotionEffectsTextFocusAndPhotosensitivity()
        {
            var profile=ArenaAccessibilityProfile.SafeDefault();profile.animationSpeed=99f;profile.Normalize();Assert.That(profile.subtitles,Is.True);Assert.That(profile.meaningfulAudioCaptions,Is.True);Assert.That(profile.reducedMotion,Is.True);Assert.That(profile.reducedEffects,Is.True);Assert.That(profile.noFlash,Is.True);Assert.That(profile.focusEnhancement,Is.True);Assert.That(profile.textScale,Is.GreaterThanOrEqualTo(1.5f));Assert.That(profile.animationSpeed,Is.EqualTo(2f));Assert.That(profile.cameraMotion,Is.EqualTo(0f));
        }

        [Test]
        public void CameraDirector_PrioritizesCriticalEventsAndSupportsThreeControlModes()
        {
            Assert.That(ArenaCameraDirector.Priority(ArenaCameraEvent.CoreThreat),Is.GreaterThan(ArenaCameraDirector.Priority(ArenaCameraEvent.ScoreSwing)));
            Assert.That(ArenaCameraDirector.Priority(ArenaCameraEvent.SimultaneousCritical),Is.GreaterThan(ArenaCameraDirector.Priority(ArenaCameraEvent.Ultimate)));
            var root=new GameObject("CameraModeTest");try{var camera=root.AddComponent<Camera>();var director=root.AddComponent<ArenaCameraDirector>();director.Configure(camera);director.SetReducedMotion(true);director.SetMode(ArenaCameraMode.Director);Assert.That(director.FrameEvent(ArenaCameraEvent.SimultaneousCritical),Is.True);Assert.That(director.CurrentRig,Is.EqualTo(ArenaCameraRig.TacticalOverview));director.UserOverride();Assert.That(director.Mode,Is.EqualTo(ArenaCameraMode.Manual));Assert.That(director.FrameEvent(ArenaCameraEvent.CoreThreat),Is.False);director.SetMode(ArenaCameraMode.FrontLock,"forge");Assert.That(director.FrameEvent(ArenaCameraEvent.Selection,"archive"),Is.True);Assert.That(director.CurrentRig,Is.EqualTo(ArenaCameraRig.FrontFocus));}finally{Object.DestroyImmediate(root);}
        }

        [Test]
        public void TutorialJourney_CoversSixReplayableSkippableLessonsWithoutManualDependency()
        {
            foreach(ArenaTutorialLesson lesson in Enum.GetValues(typeof(ArenaTutorialLesson))){var descriptor=ArenaTutorialJourney.Describe(lesson);Assert.That(descriptor.Objective,Is.Not.Empty);Assert.That(descriptor.Spotlight,Is.Not.Empty);Assert.That(descriptor.GhostPreview,Is.Not.Empty);Assert.That(descriptor.WorkedExample,Is.Not.Empty);Assert.That(descriptor.ErrorPrevention,Is.Not.Empty);Assert.That(descriptor.WhyLink,Does.StartWith("Why:"));Assert.That(descriptor.Celebration,Is.Not.Empty);Assert.That(descriptor.Skippable,Is.True);Assert.That(descriptor.Replayable,Is.True);}
        }

        [Test]
        public void Debrief_ConnectsEveryClaimToReplayAndSupportsTwoInteractionRematch()
        {
            var summary=ArenaDebriefExperience.FoundationFixture();Assert.That(summary.StrategicLesson,Is.Not.Empty);Assert.That(summary.QuickRematchInteractions,Is.LessThan(3));Assert.That(summary.EpisodeStatus,Does.Contain("GENERATED"));Assert.That(summary.Provenance,Does.Contain("replay"));Assert.That(summary.NextExperiment,Is.Not.Empty);Assert.That(summary.Items.Length,Is.GreaterThanOrEqualTo(6));foreach(var item in summary.Items){Assert.That(item.Claim,Is.Not.Empty);Assert.That(item.ReplayEvidence,Does.StartWith("replay:"));Assert.That(item.LearningHook,Is.Not.Empty);}
        }

        [Test]
        public void GeneratedScene_ContainsProtectedHudAndAuthoredWorldLayers()
        {
            HapaArenaGreyboxBuilder.CreateScene();
            Assert.That(GameObject.Find("TopRibbon"),Is.Not.Null);
            Assert.That(GameObject.Find("PlanningRail"),Is.Not.Null);
            Assert.That(GameObject.Find("WhyRail"),Is.Not.Null);
            Assert.That(GameObject.Find("ReplayTransport"),Is.Not.Null);
            Object.FindFirstObjectByType<ArenaGreyboxMatchPresenter>().Initialize();
            Assert.That(GameObject.Find("HorizonRailWest"),Is.Not.Null);
            Assert.That(GameObject.Find("Objective_artifact"),Is.Not.Null);
        }

        private static float ColorDistance(Color a,Color b)
            => Mathf.Sqrt(Mathf.Pow(a.r-b.r,2)+Mathf.Pow(a.g-b.g,2)+Mathf.Pow(a.b-b.b,2));
    }
}
