using System;
using System.IO;
using Hapa.Arena.Content;
using Hapa.Arena.Presentation;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Hapa.Arena.Editor
{
    public static class HapaArenaGreyboxBuilder
    {
        public const string ScenePath = "Assets/HapaArena/Scenes/StemFleetArenaGreybox.unity";
        public const string FixturePath = "Assets/HapaArena/Resources/FoundationGreyboxMatch.json";
        public const string PlayerPath = "Builds/HapaArenaGreybox/HapaArenaGreybox.app";

        [MenuItem("Hapa/Arena/Create Foundation Greybox Match")]
        public static void CreateScene()
        {
            var fixture = AssetDatabase.LoadAssetAtPath<TextAsset>(FixturePath);
            if (fixture == null) throw new FileNotFoundException("Greybox fixture missing", FixturePath);
            var catalog = AssetDatabase.LoadAssetAtPath<ArenaPresentationCatalog>(HapaArenaSceneBuilder.CatalogPath);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<ArenaPresentationCatalog>();
                AssetDatabase.CreateAsset(catalog, HapaArenaSceneBuilder.CatalogPath);
            }
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "StemFleetArenaGreybox";
            var composition = new GameObject("HapaArena_GreyboxComposition");
            var surface = Root("SurfaceRoot", composition.transform);
            var airspace = Root("AirspaceRoot", composition.transform);
            var hud = Root("HudRoot", composition.transform);
            var cameraObject = new GameObject("ArenaCamera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.SetParent(composition.transform, false);
            cameraObject.transform.position = new Vector3(0, 19.5f, -22.5f);
            cameraObject.transform.rotation = Quaternion.Euler(39, 0, 0);
            var camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = ArenaVisualTheme.Void;
            camera.fieldOfView = 46;
            camera.allowHDR = true;
            camera.allowMSAA = true;
            var lightObject = new GameObject("KeyLight");
            lightObject.transform.SetParent(composition.transform, false);
            lightObject.transform.rotation = Quaternion.Euler(48, -32, 0);
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = ArenaVisualTheme.KeyLight;
            light.intensity = 2.05f;
            light.shadows = LightShadows.Soft;
            var rimA=AddLight("TeamARim",composition.transform,new Vector3(-11,8,-3),ArenaVisualTheme.TeamA,LightType.Point,5.5f,18f);
            var rimB=AddLight("TeamBRim",composition.transform,new Vector3(11,8,3),ArenaVisualTheme.TeamB,LightType.Point,5.5f,18f);
            var artifactFill=AddLight("ArtifactGlow",composition.transform,new Vector3(0,7,0),ArenaVisualTheme.Artifact,LightType.Point,4.5f,14f);
            composition.AddComponent<ArenaLightingRig>().Configure(light,rimA,rimB,artifactFill);
            composition.AddComponent<ArenaBootstrap>().Configure(surface, airspace, hud, camera, catalog);
            composition.AddComponent<ArenaCameraDirector>().Configure(camera);
            composition.AddComponent<ArenaPostProcessRig>().Configure(camera);

            var canvasObject = new GameObject("ArenaHUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(hud, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 1;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1600, 900);
            scaler.matchWidthOrHeight = .5f;
            Panel("TopRibbon",canvasObject.transform,new Vector2(0,0),new Vector2(1600,104),new Vector2(.5f,1),ArenaVisualTheme.PanelAt(.96f),ArenaVisualTheme.Artifact);
            var planningRail=Panel("PlanningRail",canvasObject.transform,new Vector2(12,-102),new Vector2(430,450),new Vector2(0,1),ArenaVisualTheme.PanelAt(.93f),ArenaVisualTheme.TeamA);
            var whyRail=Panel("WhyRail",canvasObject.transform,new Vector2(-12,-102),new Vector2(380,340),new Vector2(1,1),ArenaVisualTheme.PanelAt(.92f),ArenaVisualTheme.Warning);
            var replayTransport=Panel("ReplayTransport",canvasObject.transform,new Vector2(0,10),new Vector2(760,145),new Vector2(.5f,0),ArenaVisualTheme.PanelAt(.94f),ArenaVisualTheme.Archive);
            TextBlock("PlanningHeader",canvasObject.transform,"PLANNING // OWN SEAT",11,TextAnchor.MiddleLeft,new Vector2(22,-104),new Vector2(390,26),new Vector2(0,1)).color=ArenaVisualTheme.TeamA;
            TextBlock("WhyHeader",canvasObject.transform,"WHY // CAUSAL TRACE",11,TextAnchor.MiddleLeft,new Vector2(-24,-104),new Vector2(340,26),new Vector2(1,1)).color=ArenaVisualTheme.Warning;
            TextBlock("ReplayHeader",canvasObject.transform,"REPLAY // PRESENTATION ONLY",11,TextAnchor.MiddleCenter,new Vector2(0,140),new Vector2(600,24),new Vector2(.5f,0)).color=ArenaVisualTheme.Archive;
            var status = TextBlock("MatchStatus", canvasObject.transform, "MUSTER // LOADING", 22, TextAnchor.MiddleLeft, new Vector2(18, -18), new Vector2(760, 44), new Vector2(0, 1));
            var scores = TextBlock("FrontScores", canvasObject.transform, "FRONT SCORES", 19, TextAnchor.MiddleCenter, new Vector2(0, -68), new Vector2(1120, 42), new Vector2(.5f, 1));
            var resources = TextBlock("Resources", canvasObject.transform, "RESOURCES", 17, TextAnchor.MiddleRight, new Vector2(-18, -18), new Vector2(780, 44), new Vector2(1, 1));
            var replayLabel = TextBlock("ReplayStatus", canvasObject.transform, "REPLAY", 15, TextAnchor.MiddleLeft, new Vector2(-350, 90), new Vector2(300, 36), new Vector2(.5f, 0));
            var why = TextBlock("Why", canvasObject.transform, "WHY", 14, TextAnchor.UpperLeft, new Vector2(-24, -160), new Vector2(340, 54), new Vector2(1, 1));
            why.horizontalOverflow = HorizontalWrapMode.Wrap;
            why.verticalOverflow = VerticalWrapMode.Overflow;
            var whyDetail = TextBlock("WhyDetail", canvasObject.transform, "DETAIL", 12, TextAnchor.UpperLeft, new Vector2(-24, -220), new Vector2(340, 120), new Vector2(1, 1));
            whyDetail.horizontalOverflow = HorizontalWrapMode.Wrap; whyDetail.verticalOverflow = VerticalWrapMode.Overflow;
            var sliderObject = new GameObject("ReplaySlider", typeof(RectTransform), typeof(Slider));
            sliderObject.transform.SetParent(canvasObject.transform, false);
            var slider = sliderObject.GetComponent<Slider>();
            Place(slider.GetComponent<RectTransform>(), new Vector2(-350, 66), new Vector2(520, 20), new Vector2(.5f, 0));
            var play = MakeButton("Play", canvasObject.transform, new Vector2(185, 22), new Vector2(90, 42),new Vector2(.5f,0));
            var pause = MakeButton("Pause", canvasObject.transform, new Vector2(285, 22), new Vector2(90, 42),new Vector2(.5f,0));
            var step = MakeButton("Step", canvasObject.transform, new Vector2(185, 68), new Vector2(90, 38),new Vector2(.5f,0));
            var restart = MakeButton("Restart", canvasObject.transform, new Vector2(285, 68), new Vector2(90, 38),new Vector2(.5f,0));
            StyleButton(play,ArenaVisualTheme.Confirmed);StyleButton(step,ArenaVisualTheme.Archive);
            var whyForge = MakeButton("Forge", canvasObject.transform, new Vector2(-294, -108), new Vector2(82, 40), new Vector2(1, 1));
            var whyArtifact = MakeButton("Artifact", canvasObject.transform, new Vector2(-204, -108), new Vector2(82, 40), new Vector2(1, 1));
            var whyArchive = MakeButton("Archive", canvasObject.transform, new Vector2(-114, -108), new Vector2(82, 40), new Vector2(1, 1));
            var whyToggle = MakeButton("Detail", canvasObject.transform, new Vector2(-24, -108), new Vector2(82, 40), new Vector2(1, 1));
            StyleButton(whyForge,ArenaVisualTheme.Forge);StyleButton(whyArtifact,ArenaVisualTheme.Artifact);StyleButton(whyArchive,ArenaVisualTheme.Archive);StyleButton(whyToggle,ArenaVisualTheme.Warning);
            var intentCycle = MakeButton("Intent >", canvasObject.transform, new Vector2(20, -116), new Vector2(90, 40), new Vector2(0, 1));
            var intentValue = TextBlock("IntentValue", canvasObject.transform, "Attack", 13, TextAnchor.MiddleLeft, new Vector2(120, -116), new Vector2(80, 40), new Vector2(0, 1));
            var frontCycle = MakeButton("Front >", canvasObject.transform, new Vector2(210, -116), new Vector2(90, 40), new Vector2(0, 1));
            var frontValue = TextBlock("FrontValue", canvasObject.transform, "Forge", 13, TextAnchor.MiddleLeft, new Vector2(310, -116), new Vector2(90, 40), new Vector2(0, 1));
            var publishIntent = MakeButton("Publish", canvasObject.transform, new Vector2(20, -164), new Vector2(120, 40), new Vector2(0, 1));
            var saveDraft = MakeButton("Save order", canvasObject.transform, new Vector2(150, -164), new Vector2(130, 40), new Vector2(0, 1));
            var lockMine = MakeButton("Lock mine", canvasObject.transform, new Vector2(290, -164), new Vector2(115, 40), new Vector2(0, 1));
            var proposeShared = MakeButton("Propose resource", canvasObject.transform, new Vector2(20, -212), new Vector2(155, 40), new Vector2(0, 1));
            var inspectLocked = MakeButton("Inspect after Lock", canvasObject.transform, new Vector2(185, -212), new Vector2(170, 40), new Vector2(0, 1));
            StyleButton(publishIntent,ArenaVisualTheme.TeamA);StyleButton(lockMine,ArenaVisualTheme.Warning);StyleButton(inspectLocked,ArenaVisualTheme.Archive);
            var publicIntent = TextBlock("PublicIntent", canvasObject.transform, "TEAM INTENT // not published", 12, TextAnchor.UpperLeft, new Vector2(20, -264), new Vector2(390, 44), new Vector2(0, 1));
            var privateOrder = TextBlock("PrivateOrder", canvasObject.transform, "MY EXACT ORDER // private draft not saved", 12, TextAnchor.UpperLeft, new Vector2(20, -310), new Vector2(390, 44), new Vector2(0, 1));
            var costPreview = TextBlock("CostPreview", canvasObject.transform, "SERVER PREVIEW // waiting for a legal draft", 12, TextAnchor.UpperLeft, new Vector2(20, -356), new Vector2(390, 44), new Vector2(0, 1));
            var sharedProposal = TextBlock("SharedProposal", canvasObject.transform, "SHARED RESOURCE // no proposal", 12, TextAnchor.UpperLeft, new Vector2(20, -402), new Vector2(390, 44), new Vector2(0, 1));
            var planningTiming = TextBlock("PlanningTiming", canvasObject.transform, "PLAN 0.0s / 90s target", 12, TextAnchor.UpperLeft, new Vector2(20, -448), new Vector2(390, 44), new Vector2(0, 1));
            var gameFeelPhase = TextBlock("GameFeelPhase", canvasObject.transform, "LOCAL INPUT", 16, TextAnchor.MiddleCenter, new Vector2(0, 122), new Vector2(760, 32), new Vector2(.5f, 0));
            var gameFeelBarObject = new GameObject("GameFeelBar",typeof(RectTransform),typeof(Image));gameFeelBarObject.transform.SetParent(canvasObject.transform,false);var gameFeelBar=gameFeelBarObject.GetComponent<Image>();gameFeelBar.type=Image.Type.Filled;gameFeelBar.fillMethod=Image.FillMethod.Horizontal;Place(gameFeelBar.rectTransform,new Vector2(0,108),new Vector2(620,8),new Vector2(.5f,0));
            var gameFeelAccessibility = TextBlock("GameFeelAccessibility", canvasObject.transform, "SUBTITLES ON", 12, TextAnchor.MiddleCenter, new Vector2(0, 82), new Vector2(820, 26), new Vector2(.5f, 0));
            var musterRoot=new GameObject("MusterOverlay",typeof(RectTransform),typeof(Image));musterRoot.transform.SetParent(canvasObject.transform,false);var musterImage=musterRoot.GetComponent<Image>();musterImage.color=ArenaVisualTheme.Void;Place(musterImage.rectTransform,Vector2.zero,new Vector2(1600,900),new Vector2(.5f,.5f));
            TextBlock("MusterTitle",musterRoot.transform,"MUSTER // FIVE AVATARS // CARDS OWN IDENTITY · PROVISION OWNS POWER",24,TextAnchor.MiddleCenter,new Vector2(0,-28),new Vector2(1320,48),new Vector2(.5f,1));
            var musterCards=new Button[5];var labels=new[]{"RED\nVANGUARD\nP23 // SOURCE","BLUE\nCONTROLLER\nP23 // SOURCE","GREEN\nSUPPORT\nP23 // SOURCE","FALKA\nCARRY\nP23 // SOURCE","CC\nROAMER\nP23 // SOURCE"};var glyphs=new[]{"V","C","S","A","R"};var accents=new[]{ArenaVisualTheme.TeamB,ArenaVisualTheme.TeamA,ArenaVisualTheme.Confirmed,ArenaVisualTheme.Warning,ArenaVisualTheme.Artifact};for(var index=0;index<5;index++)musterCards[index]=MakeMusterCard(labels[index],glyphs[index],accents[index],musterRoot.transform,new Vector2(-520+index*260,-110));
            Panel("MusterSelectionPanel",musterRoot.transform,new Vector2(-360,-346),new Vector2(590,130),new Vector2(.5f,1),ArenaVisualTheme.PanelAt(.98f),ArenaVisualTheme.TeamA);
            Panel("MusterForecastPanel",musterRoot.transform,new Vector2(300,-346),new Vector2(650,170),new Vector2(.5f,1),ArenaVisualTheme.PanelAt(.98f),ArenaVisualTheme.Warning);
            var musterSelection=TextBlock("MusterSelection",musterRoot.transform,"SELECTED",15,TextAnchor.UpperLeft,new Vector2(-360,-360),new Vector2(550,82),new Vector2(.5f,1));musterSelection.horizontalOverflow=HorizontalWrapMode.Wrap;musterSelection.verticalOverflow=VerticalWrapMode.Overflow;
            var musterForecast=TextBlock("MusterForecast",musterRoot.transform,"FORECAST",15,TextAnchor.UpperLeft,new Vector2(300,-360),new Vector2(610,140),new Vector2(.5f,1));musterForecast.horizontalOverflow=HorizontalWrapMode.Wrap;musterForecast.verticalOverflow=VerticalWrapMode.Overflow;
            var musterSource=TextBlock("MusterSource",musterRoot.transform,"SOURCE",14,TextAnchor.UpperLeft,new Vector2(-360,-500),new Vector2(560,76),new Vector2(.5f,1));musterSource.horizontalOverflow=HorizontalWrapMode.Wrap;musterSource.verticalOverflow=VerticalWrapMode.Overflow;
            var musterMove=MakeButton("Move selected right",musterRoot.transform,new Vector2(-650,86),new Vector2(210,50),new Vector2(.5f,0));var musterInspect=MakeButton("Inspect source",musterRoot.transform,new Vector2(-425,86),new Vector2(180,50),new Vector2(.5f,0));var musterUnconventional=MakeButton("Try off-role",musterRoot.transform,new Vector2(-230,86),new Vector2(170,50),new Vector2(.5f,0));var musterLock=MakeButton("Lock roster",musterRoot.transform,new Vector2(470,86),new Vector2(180,50),new Vector2(.5f,0));
            var eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            eventSystem.transform.SetParent(composition.transform, false);
            composition.AddComponent<ArenaGreyboxMatchPresenter>().Configure(fixture, surface, airspace, camera, status, scores, resources, replayLabel, why, whyDetail, new[]{whyForge,whyArtifact,whyArchive}, whyToggle, slider, play, pause, step, restart);
            composition.AddComponent<ArenaPlanningPanel>().Configure(intentCycle,frontCycle,intentValue,frontValue,publishIntent,saveDraft,proposeShared,lockMine,inspectLocked,publicIntent,privateOrder,costPreview,sharedProposal,planningTiming);
            composition.AddComponent<ArenaGameFeelPanel>().Configure(gameFeelPhase,gameFeelBar,gameFeelAccessibility);
            composition.AddComponent<ArenaMusterPanel>().Configure(musterRoot,musterCards,musterMove,musterInspect,musterUnconventional,musterLock,musterSelection,musterForecast,musterSource);
            composition.AddComponent<ArenaHudLayoutController>().Configure(planningRail.rectTransform,whyRail.rectTransform,replayTransport.rectTransform);
            musterRoot.SetActive(false);
            if (!EditorSceneManager.SaveScene(scene, ScenePath)) throw new InvalidOperationException("Failed to save greybox scene.");
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        public static void BuildCaptureAndPlayer()
        {
            CreateScene();
            var presenter = UnityEngine.Object.FindFirstObjectByType<ArenaGreyboxMatchPresenter>();
            if (presenter == null) throw new InvalidOperationException("Greybox presenter missing.");
            presenter.Initialize();
            var output = Environment.GetEnvironmentVariable("HAPA_ARENA_GREYBOX_OUTPUT");
            if (string.IsNullOrWhiteSpace(output)) throw new InvalidOperationException("HAPA_ARENA_GREYBOX_OUTPUT is required.");
            Directory.CreateDirectory(output);
            var lighting=UnityEngine.Object.FindFirstObjectByType<ArenaLightingRig>();lighting.Apply(ArenaLightingQuality.Low);Capture(presenter,Path.Combine(output,"unity-lighting-low.png"));lighting.Apply(ArenaLightingQuality.Medium);Capture(presenter,Path.Combine(output,"unity-lighting-medium.png"));lighting.Apply(ArenaLightingQuality.High);Capture(presenter,Path.Combine(output,"unity-lighting-high.png"));
            var post=UnityEngine.Object.FindFirstObjectByType<ArenaPostProcessRig>();post.Apply(ArenaPostProcessQuality.Low);Capture(presenter,Path.Combine(output,"unity-postprocess-low.png"));post.Apply(ArenaPostProcessQuality.Medium);Capture(presenter,Path.Combine(output,"unity-postprocess-medium.png"));post.Apply(ArenaPostProcessQuality.High);Capture(presenter,Path.Combine(output,"unity-postprocess-high.png"));post.SetReducedEffects(true);Capture(presenter,Path.Combine(output,"unity-postprocess-reduced-effects.png"));post.SetReducedEffects(false);post.Apply(ArenaPostProcessQuality.High);
            presenter.SetAvatarProxyProofMode(true);Capture(presenter,Path.Combine(output,"unity-avatar-proxy-states.png"));presenter.SetAvatarProxyProofMode(false);presenter.SetShipProxyProofMode(true);Capture(presenter,Path.Combine(output,"unity-ship-proxy-classes.png"));presenter.SetShipProxyProofMode(false);
            presenter.SetWorldStatusProofMode(ArenaWorldStatusDensity.Overview,true);Capture(presenter,Path.Combine(output,"unity-world-status-overview.png"));presenter.SetWorldStatusProofMode(ArenaWorldStatusDensity.Focus,true);Capture(presenter,Path.Combine(output,"unity-world-status-focus.png"));presenter.SetWorldStatusProofMode(ArenaWorldStatusDensity.Maximum,true);Capture(presenter,Path.Combine(output,"unity-world-status-maximum.png"));presenter.SetWorldStatusProofMode(ArenaWorldStatusDensity.Overview,false);
            var director=UnityEngine.Object.FindFirstObjectByType<ArenaCameraDirector>();director.SetReducedMotion(true);foreach(ArenaCameraRig rig in Enum.GetValues(typeof(ArenaCameraRig))){director.SelectRig(rig);Capture(presenter,Path.Combine(output,$"unity-camera-{rig.ToString().ToLowerInvariant()}.png"));}director.SelectRig(ArenaCameraRig.TacticalOverview);director.SetReducedMotion(false);
            director.SetReducedMotion(true);foreach(var frontId in new[]{"forge","artifact","archive"}){director.SelectRig(ArenaCameraRig.FrontFocus,frontId);Capture(presenter,Path.Combine(output,$"unity-environment-{frontId}.png"));}director.SelectRig(ArenaCameraRig.TacticalOverview);director.SetReducedMotion(false);
            var muster=UnityEngine.Object.FindFirstObjectByType<ArenaMusterPanel>(FindObjectsInactive.Include);muster.Show();muster.Select(1);muster.InspectSource();Capture(presenter,Path.Combine(output,"unity-muster-ready.png"));muster.ShowUnconventionalForecast();Capture(presenter,Path.Combine(output,"unity-muster-warning.png"));muster.ShowUnconventionalForecast();muster.LockRoster();Capture(presenter,Path.Combine(output,"unity-muster-locked.png"));muster.Hide();presenter.SetPilotEmbodimentProofMode("READABLE");Capture(presenter,Path.Combine(output,"unity-pilot-embodiment-readable.png"));presenter.SetPilotEmbodimentProofMode("DISTRESS_RETURN");var embodimentWarm=Path.Combine(output,"unity-pilot-embodiment-warm.png");Capture(presenter,embodimentWarm);Capture(presenter,Path.Combine(output,"unity-pilot-embodiment-distress-return.png"));File.Delete(embodimentWarm);presenter.SetPilotEmbodimentProofMode("OFF");presenter.SetFoundationEmbodimentProofMode("WAVE_TWO","READABLE");Capture(presenter,Path.Combine(output,"unity-foundation-embodiment-wave-two.png"));presenter.SetFoundationEmbodimentProofMode("WAVE_THREE","READABLE");var waveThreeWarm=Path.Combine(output,"unity-foundation-embodiment-wave-three-warm.png");Capture(presenter,waveThreeWarm);Capture(presenter,Path.Combine(output,"unity-foundation-embodiment-wave-three.png"));File.Delete(waveThreeWarm);presenter.SetFoundationEmbodimentProofMode("WAVE_THREE","AGGREGATE");Capture(presenter,Path.Combine(output,"unity-foundation-embodiment-aggregate.png"));presenter.SetFoundationEmbodimentProofMode("WAVE_THREE","OFF");
            var feel=UnityEngine.Object.FindFirstObjectByType<ArenaGameFeelPanel>();feel.ShowLocalInput();var localWarm=Path.Combine(output,"unity-gamefeel-local-warm.png");Capture(presenter,localWarm);Capture(presenter,Path.Combine(output,"unity-gamefeel-local-input.png"));File.Delete(localWarm);feel.ShowVariantInstant();Capture(presenter,Path.Combine(output,"unity-gamefeel-variant-a-instant.png"));feel.ShowVariantFoundation();Capture(presenter,Path.Combine(output,"unity-gamefeel-variant-b-foundation.png"));feel.ShowVariantHeavy();Capture(presenter,Path.Combine(output,"unity-gamefeel-variant-c-heavy.png"));feel.ShowAuthorityLock();
            var planning=UnityEngine.Object.FindFirstObjectByType<ArenaPlanningPanel>();planning.Initialize();planning.CycleIntent();planning.CycleIntent();planning.CycleFront();planning.PublishIntent();planning.SaveDraft();planning.ProposeShared();planning.LockMine();planning.InspectAfterLock();Capture(presenter,Path.Combine(output,"unity-planning-locked.png"));
            feel.ShowAnticipation();Capture(presenter,Path.Combine(output,"unity-gamefeel-anticipation.png"));
            for (var index = 0; index < 3; index++) presenter.Step();
            feel.ShowImpact();Capture(presenter,Path.Combine(output,"unity-gamefeel-impact.png"));
            Capture(presenter, Path.Combine(output, "unity-greybox-midmatch.png"));
            presenter.PlayToEndImmediate();
            presenter.SelectWhyFront(0);
            presenter.ToggleWhyDetail();
            Capture(presenter, Path.Combine(output, "unity-greybox-final.png"));
            feel.ShowMaximumDensity();Capture(presenter,Path.Combine(output,"unity-gamefeel-max-density.png"));presenter.SetScaleFantasyProofMode("SCREEN");Capture(presenter,Path.Combine(output,"unity-scale-fantasy-screen.png"));presenter.SetScaleFantasyProofMode("SIGNAL_MESH");Capture(presenter,Path.Combine(output,"unity-scale-fantasy-signal-mesh.png"));presenter.SetScaleFantasyProofMode("OFF");presenter.RestagePulse(2);presenter.SetCinematicRevealProofMode("ANTICIPATION");Capture(presenter,Path.Combine(output,"unity-cinematic-reveal-anticipation.png"));presenter.SetCinematicRevealProofMode("RESOLVE");Capture(presenter,Path.Combine(output,"unity-cinematic-reveal-resolve.png"));presenter.SetCinematicRevealProofMode("TURNING_POINT");Capture(presenter,Path.Combine(output,"unity-cinematic-reveal-turning-point.png"));presenter.SetCinematicRevealProofMode("REDUCED_MOTION");Capture(presenter,Path.Combine(output,"unity-cinematic-reveal-reduced-motion.png"));presenter.SetCinematicRevealProofMode("OFF");presenter.SetSponsorBondProofMode("LAUNCH");Capture(presenter,Path.Combine(output,"unity-sponsor-bond-launch.png"));presenter.SetSponsorBondProofMode("CLUTCH");Capture(presenter,Path.Combine(output,"unity-sponsor-bond-clutch.png"));presenter.SetSponsorBondProofMode("DISTRESS");Capture(presenter,Path.Combine(output,"unity-sponsor-bond-distress.png"));presenter.SetSponsorBondProofMode("RECALL");Capture(presenter,Path.Combine(output,"unity-sponsor-bond-recall.png"));presenter.SetSponsorBondProofMode("RETURN");Capture(presenter,Path.Combine(output,"unity-sponsor-bond-return.png"));presenter.SetSponsorBondProofMode("DISTRESS",true);Capture(presenter,Path.Combine(output,"unity-sponsor-bond-reduced-motion.png"));presenter.SetSponsorBondProofMode("OFF");presenter.PlayToEndImmediate();
            director.SetReducedMotion(true);director.SelectRig(ArenaCameraRig.FrontFocus,"artifact");presenter.RestagePulse(3);presenter.SetCinematicRevealProofMode("TURNING_POINT");presenter.SelectWhyFront(1);presenter.SetWhyDetail(true);feel.ShowRecovery();Capture(presenter,Path.Combine(output,"unity-aa-reference-slice.png"));presenter.SetWhyDetail(false);presenter.SetCinematicRevealProofMode("OFF");director.SelectRig(ArenaCameraRig.TacticalOverview);director.SetReducedMotion(false);presenter.PlayToEndImmediate();
            foreach(var mode in new[]{"MOTION","VFX","VFX_LOW","ROSTER","FLEET","UI","ENVIRONMENT"}){presenter.SetAAPolishProofMode(mode);Capture(presenter,Path.Combine(output,$"unity-aa-{mode.ToLowerInvariant().Replace('_','-')}.png"));presenter.SetAAPolishProofMode("OFF");}
            foreach(ArenaFormationKind formation in Enum.GetValues(typeof(ArenaFormationKind))){presenter.SetFormationProofMode(formation);Capture(presenter,Path.Combine(output,$"unity-aa-formation-{formation.ToString().ToLowerInvariant()}.png"));}presenter.SetFormationProofMode(ArenaFormationKind.SignalMesh,true);Capture(presenter,Path.Combine(output,"unity-aa-formation-reduced-motion.png"));presenter.SetAAPolishProofMode("OFF");
            presenter.SetAudioVisualProofMode();Capture(presenter,Path.Combine(output,"unity-aa-audio-visual-sync.png"));presenter.SetAAPolishProofMode("OFF");
            foreach(ArenaTutorialLesson lesson in Enum.GetValues(typeof(ArenaTutorialLesson))){presenter.SetTutorialProofMode(lesson);Capture(presenter,Path.Combine(output,$"unity-aa-tutorial-{lesson.ToString().ToLowerInvariant()}.png"));}presenter.SetAAPolishProofMode("OFF");
            foreach(ArenaResourceKind resource in Enum.GetValues(typeof(ArenaResourceKind))){presenter.SetResourceFailureProofMode(resource);Capture(presenter,Path.Combine(output,$"unity-aa-resource-failure-{resource.ToString().ToLowerInvariant()}.png"));}presenter.SetAAPolishProofMode("OFF");
            presenter.SetDebriefProofMode();Capture(presenter,Path.Combine(output,"unity-aa-debrief-return-lesson.png"));presenter.SetAAPolishProofMode("OFF");
            director.SetReducedMotion(true);director.SelectRig(ArenaCameraRig.TacticalOverview);Capture(presenter,Path.Combine(output,"unity-aa-reference-1280x720.png"),1280,720);Capture(presenter,Path.Combine(output,"unity-aa-reference-1920x1080.png"),1920,1080);director.SetReducedMotion(false);
            presenter.SetAccessibilityProofMode(true);
            feel.SetAccessibilityMode(true,true);
            var accessibilityWarmup=Path.Combine(output,"unity-greybox-accessibility-warmup.png");
            Capture(presenter,accessibilityWarmup);
            Capture(presenter, Path.Combine(output, "unity-greybox-accessibility-proof.png"));
            File.Delete(accessibilityWarmup);
            presenter.SetAccessibilityProofMode(false);
            feel.SetAccessibilityMode(false,false);feel.ShowRecovery();
            if (!presenter.FinalAgreement) throw new InvalidOperationException("Unity final hashes diverged from the pinned headless fixture.");
            var report = new GreyboxEvidence
            {
                schemaVersion = "hapa.arena-unity-greybox-evidence.v1", pass = true, eventCount = 25, pulseCount = 6, frontCount = 3, avatarCount = 10, shipCount = 20,
                expectedHeadHash = presenter.ExpectedHeadHash, actualHeadHash = presenter.ActualHeadHash, expectedFinalStateHash = presenter.ExpectedStateHash, actualFinalStateHash = presenter.ActualStateHash,
                sourceReplayHash = "sha256:086514f3820a3fe429808453336a38d3d4963a2e8827924426a8d3458c0235b6", truthStatus = "verified_authority_agreement_with_synthetic_presentation_projection", humanComprehension = "NOT_OBSERVED"
            };
            File.WriteAllText(Path.Combine(output, "unity-greybox-validation-report.json"), JsonUtility.ToJson(report, true) + Environment.NewLine);
            var projectRoot = Directory.GetParent(Application.dataPath)?.FullName ?? string.Empty;
            var player = Path.Combine(projectRoot, PlayerPath);
            Directory.CreateDirectory(Path.GetDirectoryName(player) ?? projectRoot);
            var build = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { ScenePath }, locationPathName = player, target = BuildTarget.StandaloneOSX, options = BuildOptions.Development });
            if (build.summary.result != BuildResult.Succeeded) throw new InvalidOperationException($"Greybox player build failed: {build.summary.result} ({build.summary.totalErrors} errors).");
        }

        public static void CaptureSponsorProof()
        {
            CreateScene();var presenter=UnityEngine.Object.FindFirstObjectByType<ArenaGreyboxMatchPresenter>();if(presenter==null)throw new InvalidOperationException("Greybox presenter missing.");presenter.Initialize();var beat=Environment.GetEnvironmentVariable("HAPA_ARENA_SPONSOR_BEAT");var output=Environment.GetEnvironmentVariable("HAPA_ARENA_SPONSOR_OUTPUT");if(string.IsNullOrWhiteSpace(beat)||string.IsNullOrWhiteSpace(output))throw new InvalidOperationException("Sponsor beat and output are required.");presenter.SetSponsorBondProofMode(beat);var warm=output+".warm.png";Capture(presenter,warm);Capture(presenter,output);File.Delete(warm);
        }

        private static Transform Root(string name, Transform parent) { var value = new GameObject(name).transform; value.SetParent(parent, false); return value; }
        private static Text TextBlock(string name, Transform parent, string value, int size, TextAnchor alignment, Vector2 position, Vector2 dimensions, Vector2 anchor)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text), typeof(Shadow)); go.transform.SetParent(parent, false); var text = go.GetComponent<Text>();
            text.text = value; text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); text.fontSize = size; text.fontStyle = FontStyle.Bold; text.color = ArenaVisualTheme.TextPrimary; text.alignment = alignment; text.raycastTarget = false;var shadow=go.GetComponent<Shadow>();shadow.effectColor=ArenaVisualTheme.WithAlpha(ArenaVisualTheme.Black,.72f);shadow.effectDistance=new Vector2(1,-2);Place(text.rectTransform, position, dimensions, anchor); return text;
        }
        private static Button MakeButton(string label, Transform parent, Vector2 position, Vector2 dimensions, Vector2? anchorOverride=null)
        {
            var go = new GameObject(label + "Button", typeof(RectTransform), typeof(Image), typeof(Outline), typeof(Button)); go.transform.SetParent(parent, false); var image=go.GetComponent<Image>();image.color = ArenaVisualTheme.PanelRaised;var outline=go.GetComponent<Outline>();outline.effectColor=ArenaVisualTheme.WithAlpha(ArenaVisualTheme.Archive,.42f);outline.effectDistance=new Vector2(1,-1);Place(go.GetComponent<RectTransform>(), position, dimensions, anchorOverride??new Vector2(1, 0));
            var colors=ColorBlock.defaultColorBlock;colors.normalColor=ArenaVisualTheme.PanelRaised;colors.highlightedColor=Color.Lerp(ArenaVisualTheme.PanelRaised,ArenaVisualTheme.Archive,.26f);colors.pressedColor=Color.Lerp(ArenaVisualTheme.PanelRaised,ArenaVisualTheme.TeamA,.34f);colors.selectedColor=colors.highlightedColor;colors.disabledColor=ArenaVisualTheme.WithAlpha(ArenaVisualTheme.Disabled,.62f);go.GetComponent<Button>().colors=colors;
            var text = TextBlock("Label", go.transform, label.ToUpperInvariant(), 15, TextAnchor.MiddleCenter, Vector2.zero, dimensions, new Vector2(.5f, .5f)); text.rectTransform.anchorMin = Vector2.zero; text.rectTransform.anchorMax = Vector2.one; text.rectTransform.offsetMin = Vector2.zero; text.rectTransform.offsetMax = Vector2.zero; return go.GetComponent<Button>();
        }
        private static Button MakeMusterCard(string label,string glyph,Color accent,Transform parent,Vector2 position)
        {
            var card=MakeButton(label,parent,position,new Vector2(230,220),new Vector2(.5f,1));var image=card.GetComponent<Image>();image.color=ArenaVisualTheme.PanelAt(.98f);card.GetComponent<Outline>().effectColor=accent;
            var stripe=new GameObject("IdentityStripe",typeof(RectTransform),typeof(Image));stripe.transform.SetParent(card.transform,false);stripe.GetComponent<Image>().color=accent;Place(stripe.GetComponent<RectTransform>(),new Vector2(0,0),new Vector2(230,6),new Vector2(.5f,1));
            var sigil=new GameObject("RoleSigil",typeof(RectTransform),typeof(Image),typeof(Outline));sigil.transform.SetParent(card.transform,false);var sigilImage=sigil.GetComponent<Image>();sigilImage.color=ArenaVisualTheme.WithAlpha(accent,.18f);var sigilOutline=sigil.GetComponent<Outline>();sigilOutline.effectColor=accent;sigilOutline.effectDistance=new Vector2(2,-2);Place(sigil.GetComponent<RectTransform>(),new Vector2(0,-58),new Vector2(72,72),new Vector2(.5f,1));
            var glyphText=TextBlock("Glyph",sigil.transform,glyph,30,TextAnchor.MiddleCenter,Vector2.zero,new Vector2(72,72),new Vector2(.5f,.5f));glyphText.color=accent;
            var labelText=card.GetComponentInChildren<Text>();labelText.alignment=TextAnchor.LowerCenter;labelText.rectTransform.offsetMin=new Vector2(12,60);labelText.rectTransform.offsetMax=new Vector2(-12,-106);
            TextBlock("Loadout",card.transform,"2 SHIPS  ·  3 SKILLS\nPROTOCOL READY  ·  INTERNAL",11,TextAnchor.LowerCenter,new Vector2(0,12),new Vector2(206,42),new Vector2(.5f,0)).color=ArenaVisualTheme.TextSecondary;
            return card;
        }
        private static void StyleButton(Button button,Color accent)
        {
            button.GetComponent<Outline>().effectColor=accent;var colors=button.colors;colors.highlightedColor=Color.Lerp(ArenaVisualTheme.PanelRaised,accent,.30f);colors.pressedColor=Color.Lerp(ArenaVisualTheme.PanelRaised,accent,.46f);colors.selectedColor=colors.highlightedColor;button.colors=colors;
        }
        private static Image Panel(string name,Transform parent,Vector2 position,Vector2 dimensions,Vector2 anchor,Color color,Color accent)
        {
            var go=new GameObject(name,typeof(RectTransform),typeof(Image),typeof(Outline));go.transform.SetParent(parent,false);var image=go.GetComponent<Image>();image.color=color;var outline=go.GetComponent<Outline>();outline.effectColor=ArenaVisualTheme.WithAlpha(accent,.38f);outline.effectDistance=new Vector2(1,-1);Place(image.rectTransform,position,dimensions,anchor);return image;
        }
        private static Light AddLight(string name,Transform parent,Vector3 position,Color color,LightType type,float intensity,float range)
        {
            var go=new GameObject(name);go.transform.SetParent(parent,false);go.transform.position=position;var value=go.AddComponent<Light>();value.type=type;value.color=color;value.intensity=intensity;value.range=range;value.shadows=LightShadows.None;return value;
        }
        private static void Place(RectTransform rect, Vector2 position, Vector2 dimensions, Vector2 anchor) { rect.anchorMin = anchor; rect.anchorMax = anchor; rect.pivot = anchor; rect.anchoredPosition = position; rect.sizeDelta = dimensions; }
        private static void Capture(ArenaGreyboxMatchPresenter presenter, string output,int width=1600,int height=900)
        {
            Canvas.ForceUpdateCanvases(); var camera = presenter.GetComponent<ArenaBootstrap>().ArenaCamera; var target = new RenderTexture(width,height,24,RenderTextureFormat.ARGB32); var image = new Texture2D(width,height,TextureFormat.RGBA32,false);
            try { camera.targetTexture = target; for(var frame=0;frame<4;frame++){Canvas.ForceUpdateCanvases();camera.Render();} RenderTexture.active = target; image.ReadPixels(new Rect(0,0,width,height),0,0); image.Apply(); File.WriteAllBytes(output,image.EncodeToPNG()); }
            finally { camera.targetTexture = null; RenderTexture.active = null; target.Release(); UnityEngine.Object.DestroyImmediate(target); UnityEngine.Object.DestroyImmediate(image); }
        }

        [Serializable] private sealed class GreyboxEvidence
        {
            public string schemaVersion; public bool pass; public int eventCount; public int pulseCount; public int frontCount; public int avatarCount; public int shipCount; public string expectedHeadHash; public string actualHeadHash; public string expectedFinalStateHash; public string actualFinalStateHash; public string sourceReplayHash; public string truthStatus; public string humanComprehension;
        }
    }
}
