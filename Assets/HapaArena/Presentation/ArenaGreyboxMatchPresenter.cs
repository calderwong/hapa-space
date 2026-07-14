using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Hapa.Arena.Client;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Hapa.Arena.Presentation
{
    [DisallowMultipleComponent]
    public sealed class ArenaGreyboxMatchPresenter : MonoBehaviour
    {
        [SerializeField] private TextAsset fixtureAsset;
        [SerializeField] private Transform surfaceRoot;
        [SerializeField] private Transform airspaceRoot;
        [SerializeField] private Camera arenaCamera;
        [SerializeField] private Text matchStatusText;
        [SerializeField] private Text frontScoreText;
        [SerializeField] private Text resourceText;
        [SerializeField] private Text replayText;
        [SerializeField] private Text whyText;
        [SerializeField] private Text whyDetailText;
        [SerializeField] private Button[] whyFrontButtons;
        [SerializeField] private Button whyDetailButton;
        [SerializeField] private Slider replaySlider;
        [SerializeField] private Button playButton;
        [SerializeField] private Button pauseButton;
        [SerializeField] private Button stepButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private bool initializeOnStart = true;
        [SerializeField] private bool playOnStart;
        [SerializeField] private float secondsPerPulse = 1.15f;

        private readonly ArenaGreyboxReplayModel replay = new ArenaGreyboxReplayModel();
        private readonly Dictionary<string, GameObject> avatars = new Dictionary<string, GameObject>();
        private readonly Dictionary<string, GameObject[]> wings = new Dictionary<string, GameObject[]>();
        private readonly Dictionary<string, LineRenderer> previews = new Dictionary<string, LineRenderer>();
        private Material teamA, teamB, shipA, shipB, previewA, previewB;
        private GameObject proxyProofCapital;
        private ArenaVfxPool proofVfxPool;
        private readonly List<GameObject> proofVfx = new List<GameObject>();
        private Coroutine playback;
        private int selectedWhyFront;
        private bool showWhyDetail;
        private bool accessibilityProofMode;

        public bool IsInitialized { get; private set; }
        public bool FinalAgreement => replay.FinalAgreement;
        public string ActualHeadHash => replay.ActualHeadHash;
        public string ActualStateHash => replay.ActualStateHash;
        public string ExpectedHeadHash => replay.Fixture?.expectedHeadHash ?? string.Empty;
        public string ExpectedStateHash => replay.Fixture?.expectedFinalStateHash ?? string.Empty;
        public ArenaGreyboxFrame CurrentFrame => replay.CurrentFrame;
        public bool AccessibilityProofMode => accessibilityProofMode;
        public float RevealDurationSeconds => 1.25f;
        public bool RevealSkippable => true;
        public bool SponsorBeatSkippable => true;
        public bool WhyDetailVisible => showWhyDetail;

        public void Configure(TextAsset fixture, Transform surface, Transform airspace, Camera camera, Text status, Text scores, Text resources, Text replayLabel, Text why, Text whyDetail, Button[] frontButtons, Button detailButton, Slider slider, Button play, Button pause, Button step, Button restart)
        {
            fixtureAsset=fixture; surfaceRoot=surface; airspaceRoot=airspace; arenaCamera=camera; matchStatusText=status; frontScoreText=scores; resourceText=resources; replayText=replayLabel; whyText=why; whyDetailText=whyDetail; whyFrontButtons=frontButtons; whyDetailButton=detailButton; replaySlider=slider; playButton=play; pauseButton=pause; stepButton=step; restartButton=restart;
        }

        private void Start() { if (initializeOnStart) Initialize(); if (playOnStart) Play(); }
        private void Update()
        {
            var keyboard=Keyboard.current;if(keyboard==null)return;
            if (keyboard.spaceKey.wasPressedThisFrame) { if (playback == null) Play(); else Pause(); }
            if (keyboard.rightArrowKey.wasPressedThisFrame) Step();
            if (keyboard.homeKey.wasPressedThisFrame) Restart();
            if (keyboard.digit1Key.wasPressedThisFrame) SelectWhyFront(0);
            if (keyboard.digit2Key.wasPressedThisFrame) SelectWhyFront(1);
            if (keyboard.digit3Key.wasPressedThisFrame) SelectWhyFront(2);
            if (keyboard.dKey.wasPressedThisFrame) ToggleWhyDetail();
        }

        public void Initialize()
        {
            if (IsInitialized) return;
            ValidateReferences();
            var fixture=JsonUtility.FromJson<ArenaGreyboxFixture>(fixtureAsset.text);
            replay.Load(fixture);
            CreateMaterials();
            BuildWorld(fixture.frames[0]);
            replaySlider.minValue=0; replaySlider.maxValue=fixture.frames.Length-1; replaySlider.wholeNumbers=true;
            playButton.onClick.AddListener(Play); pauseButton.onClick.AddListener(Pause); stepButton.onClick.AddListener(Step); restartButton.onClick.AddListener(Restart);
            for(var index=0;index<whyFrontButtons.Length;index++){var captured=index;whyFrontButtons[index].onClick.AddListener(()=>SelectWhyFront(captured));}whyDetailButton.onClick.AddListener(ToggleWhyDetail);
            IsInitialized=true;
            ApplyFrame();
        }

        public void ValidateReferences()
        {
            if(fixtureAsset==null||surfaceRoot==null||airspaceRoot==null||arenaCamera==null)throw new InvalidOperationException("Greybox scene requires fixture, roots, and camera.");
            if(matchStatusText==null||frontScoreText==null||resourceText==null||replayText==null||whyText==null||whyDetailText==null||replaySlider==null)throw new InvalidOperationException("Greybox HUD references are incomplete.");
            if(playButton==null||pauseButton==null||stepButton==null||restartButton==null)throw new InvalidOperationException("Greybox replay controls are incomplete.");
            if(whyDetailButton==null||whyFrontButtons==null||whyFrontButtons.Length!=3)throw new InvalidOperationException("Why Inspector controls are incomplete.");
        }

        public void Play() { if (!IsInitialized) Initialize(); if (playback == null && !replay.IsComplete) playback=StartCoroutine(Playback()); }
        public void Pause() { if(playback!=null){StopCoroutine(playback);playback=null;} }
        public void Step() { if(!IsInitialized)Initialize(); Pause(); if(replay.StepPulse())ApplyFrame(); }
        public void Restart() { if(!IsInitialized)Initialize(); Pause(); replay.Reset(); ApplyFrame(); }
        public void PlayToEndImmediate() { if(!IsInitialized)Initialize(); Pause(); replay.PlayToEnd(); ApplyFrame(); }
        public void SetAccessibilityProofMode(bool enabled)
        {
            if(!IsInitialized)Initialize();
            accessibilityProofMode=enabled;
            if(enabled)
            {
                ApplyMaterialColor(teamA,ArenaVisualTheme.GrayscaleTeamA);ApplyMaterialColor(teamB,ArenaVisualTheme.GrayscaleTeamB);ApplyMaterialColor(shipA,ArenaVisualTheme.GrayscaleShipA);ApplyMaterialColor(shipB,ArenaVisualTheme.GrayscaleShipB);ApplyMaterialColor(previewA,ArenaVisualTheme.White);ApplyMaterialColor(previewB,ArenaVisualTheme.GrayscalePreviewB);
                matchStatusText.text="A11Y // GRAYSCALE // REDUCED MOTION // MUTED // SUBTITLES";
                return;
            }
            CreateMaterialColors();
            ApplyFrame();
        }

        public void SetAvatarProxyProofMode(bool enabled)
        {
            if(!IsInitialized)Initialize();
            foreach(var identity in surfaceRoot.GetComponentsInChildren<ArenaAvatarProxyIdentity>())
            {
                if(!enabled){identity.ApplyState(ArenaAvatarProxyState.Idle);continue;}
                identity.ApplyState(identity.Role==ArenaAvatarRole.Vanguard?ArenaAvatarProxyState.Selected:identity.Role==ArenaAvatarRole.Controller?ArenaAvatarProxyState.Threatened:identity.Role==ArenaAvatarRole.Support?ArenaAvatarProxyState.Disabled:ArenaAvatarProxyState.Idle);
            }
            if(enabled){matchStatusText.text="AVATAR PROXY CONTRACT // FIVE ROLE SILHOUETTES // STATE + FACING + SPONSOR";whyText.text="SELECTED ✓ // THREATENED ! // DISABLED × // NEVER COLOR-ONLY";}
            else ApplyFrame();
        }

        public void SetShipProxyProofMode(bool enabled)
        {
            if(!IsInitialized)Initialize();
            if(proxyProofCapital==null)
            {
                proxyProofCapital=CreateShipProxy("ship:proof:capital","avatar:a:1",0,2,"A",shipA,ArenaVisualTheme.ShipA);
                proxyProofCapital.transform.position=new Vector3(0,4.4f,0);proxyProofCapital.SetActive(false);
            }
            proxyProofCapital.SetActive(enabled);
            if(enabled)
            {
                var pair=wings["avatar:a:1"];pair[0].transform.position=new Vector3(-3,3.2f,0);pair[1].transform.position=new Vector3(3,3.2f,0);
                matchStatusText.text="SHIP PROXY CONTRACT // ESCORT · SPECIALIST · CAPITAL";whyText.text="SPONSOR ANCHOR + CLASS SILHOUETTE + ACTIVE/DAMAGED/DISABLED/RECALLING STATES";
            }
            else ApplyFrame();
        }

        public void SetWorldStatusProofMode(ArenaWorldStatusDensity density,bool enabled)
        {
            if(!IsInitialized)Initialize();var index=0;
            foreach(var status in surfaceRoot.GetComponentsInChildren<ArenaWorldStatusPresenter>())
            {
                status.SetDensity(density);status.SetStatus(ArenaWorldStatusKind.Selected,enabled&&index==0);status.SetStatus(ArenaWorldStatusKind.ResourceStarved,enabled&&index==1);status.SetStatus(ArenaWorldStatusKind.Disabled,enabled&&index==2);status.SetStatus(ArenaWorldStatusKind.Targeted,enabled&&index==3);status.SetStatus(ArenaWorldStatusKind.SponsorLinked,enabled&&index==4);index++;
            }
            if(enabled){matchStatusText.text=$"WORLD STATUS // {density.ToString().ToUpperInvariant()} // SHAPE + GLYPH + TEXT";whyText.text="CRITICAL STATUS SURVIVES DENSITY COLLAPSE // OVERFLOW BECOMES +N";}else ApplyFrame();
        }

        private IEnumerator Playback(){while(replay.StepPulse()){ApplyFrame();yield return new WaitForSeconds(secondsPerPulse);}playback=null;}

        private void BuildWorld(ArenaGreyboxFrame frame)
        {
            var deckMaterial=MaterialFor(ArenaVisualTheme.Deck);
            var edgeMaterial=ArenaVisualTheme.Emissive(ArenaVisualTheme.Edge,1.25f);
            Part("ArenaDeck",PrimitiveType.Cube,surfaceRoot,new Vector3(0,-.72f,0),new Vector3(28,.34f,20),deckMaterial);
            Part("HorizonRailWest",PrimitiveType.Cube,surfaceRoot,new Vector3(-13.7f,.25f,0),new Vector3(.12f,.25f,19.5f),edgeMaterial);
            Part("HorizonRailEast",PrimitiveType.Cube,surfaceRoot,new Vector3(13.7f,.25f,0),new Vector3(.12f,.25f,19.5f),edgeMaterial);
            ArenaFrontEnvironmentKit.BuildRotationCorridors(surfaceRoot);
            foreach(var front in frame.fronts)
            {
                var accent=ArenaVisualTheme.Front(front.frontId);
                ArenaFrontEnvironmentKit.BuildFront(front.frontId,surfaceRoot,FrontZ(front.frontId));
                var lane=Part($"Front_{front.frontId}",PrimitiveType.Cube,surfaceRoot,new Vector3(0,-.3f,FrontZ(front.frontId)),new Vector3(22,.35f,4.25f),MaterialFor(Color.Lerp(ArenaVisualTheme.Lane,accent,.10f)));
                lane.transform.rotation=Quaternion.Euler(0,0,0);
                Part($"FrontEdge_{front.frontId}_A",PrimitiveType.Cube,surfaceRoot,new Vector3(0,.02f,FrontZ(front.frontId)-2.02f),new Vector3(22,.055f,.07f),ArenaVisualTheme.Emissive(accent,1.4f));
                Part($"FrontEdge_{front.frontId}_B",PrimitiveType.Cube,surfaceRoot,new Vector3(0,.02f,FrontZ(front.frontId)+2.02f),new Vector3(22,.055f,.07f),ArenaVisualTheme.Emissive(accent,1.4f));
                var pedestal=Part($"ObjectivePedestal_{front.frontId}",PrimitiveType.Cylinder,surfaceRoot,new Vector3(0,.02f,FrontZ(front.frontId)),new Vector3(1.65f,.16f,1.65f),MaterialFor(ArenaVisualTheme.ObjectiveBase));
                pedestal.transform.rotation=Quaternion.identity;
                var objective=Part($"Objective_{front.frontId}",PrimitiveType.Cylinder,surfaceRoot,new Vector3(0,.3f,FrontZ(front.frontId)),new Vector3(.84f,.12f,.84f),ArenaVisualTheme.Emissive(accent,2.4f));
                objective.AddComponent<ArenaSemanticMotion>().Configure(new Vector3(0,.06f,0),new Vector3(0,18f,0),.35f,FrontZ(front.frontId)*.1f);
                CreateFrontBeacon(front.frontId,accent,-10.65f);
                CreateFrontBeacon(front.frontId,accent,10.65f);
            }
            foreach(var actor in frame.actors)
            {
                var roleIndex=RoleIndex(actor.actorId);var avatar=CreateAvatarProxy(actor.actorId,roleIndex,actor.teamId,actor.teamId=="A"?teamA:teamB,actor.teamId=="A"?ArenaVisualTheme.TeamA:ArenaVisualTheme.TeamB);avatars.Add(actor.actorId,avatar);
                var pair=new GameObject[2];for(var index=0;index<2;index++){pair[index]=CreateShipProxy($"{actor.shipId}:{index+1}",actor.actorId,roleIndex,index,actor.teamId,actor.teamId=="A"?shipA:shipB,actor.teamId=="A"?ArenaVisualTheme.ShipA:ArenaVisualTheme.ShipB);}wings.Add(actor.actorId,pair);
                var lineObject=new GameObject($"MovementPreview_{actor.actorId}");lineObject.transform.SetParent(surfaceRoot,false);var line=lineObject.AddComponent<LineRenderer>();line.positionCount=2;ArenaTelegraphLanguage.ConfigureLine(line,actor.teamId=="A"?ArenaTelegraphKind.MovementPreview:ArenaTelegraphKind.HostilePrediction,actor.teamId);previews.Add(actor.actorId,line);
            }
        }

        private GameObject CreateAvatarProxy(string id,int role,string teamId,Material bodyMaterial,Color accent)
        {
            var root=new GameObject(id);root.transform.SetParent(surfaceRoot,false);root.transform.localScale=RoleScale(role);
            var shadow=Part("ThreatBase",PrimitiveType.Cylinder,root.transform,new Vector3(0,-.92f,0),new Vector3(1.18f,.035f,1.18f),ArenaVisualTheme.Emissive(ArenaVisualTheme.WithAlpha(accent,.7f),1.15f));
            shadow.transform.localRotation=Quaternion.identity;
            Part("Torso",role==0?PrimitiveType.Cube:PrimitiveType.Capsule,root.transform,new Vector3(0,0,0),role==0?new Vector3(.9f,1.35f,.72f):new Vector3(.72f,1.35f,.72f),bodyMaterial);
            Part("ShoulderL",PrimitiveType.Sphere,root.transform,new Vector3(-.58f,.46f,0),new Vector3(.38f,.38f,.38f),bodyMaterial);
            Part("ShoulderR",PrimitiveType.Sphere,root.transform,new Vector3(.58f,.46f,0),new Vector3(.38f,.38f,.38f),bodyMaterial);
            var core=Part("IdentityCore",role%2==0?PrimitiveType.Sphere:PrimitiveType.Cube,root.transform,new Vector3(0,.3f,-.56f),new Vector3(.24f,.24f,.16f),ArenaVisualTheme.Emissive(accent,2.2f));
            core.AddComponent<ArenaSemanticMotion>().Configure(new Vector3(0,.025f,0),new Vector3(0,20f,0),.5f,role*.17f);
            if(role==0)Part("VanguardCrest",PrimitiveType.Cube,root.transform,new Vector3(0,1.1f,.1f),new Vector3(.22f,.55f,.7f),bodyMaterial);
            else if(role==1)Part("ControllerHalo",PrimitiveType.Cylinder,root.transform,new Vector3(0,1.42f,0),new Vector3(.72f,.035f,.72f),ArenaVisualTheme.Emissive(accent,1.5f));
            else if(role==2){Part("SupportWingL",PrimitiveType.Cube,root.transform,new Vector3(-.58f,.12f,.28f),new Vector3(.12f,.9f,.62f),bodyMaterial);Part("SupportWingR",PrimitiveType.Cube,root.transform,new Vector3(.58f,.12f,.28f),new Vector3(.12f,.9f,.62f),bodyMaterial);}
            else if(role==3)Part("CarrySpine",PrimitiveType.Cube,root.transform,new Vector3(0,.3f,.46f),new Vector3(.18f,1.5f,.18f),ArenaVisualTheme.Emissive(accent,1.5f));
            else Part("RoamerCrown",PrimitiveType.Sphere,root.transform,new Vector3(0,1.28f,0),new Vector3(.52f,.2f,.52f),bodyMaterial);
            var facing=Part("FacingAnchor",PrimitiveType.Cube,root.transform,new Vector3(0,-.74f,-.92f),new Vector3(.14f,.08f,.42f),ArenaVisualTheme.Emissive(accent,1.35f)).transform;
            var sponsor=new GameObject("SponsorAnchor").transform;sponsor.SetParent(root.transform,false);sponsor.localPosition=new Vector3(0,1.25f,.2f);
            root.AddComponent<ArenaAvatarProxyIdentity>().Configure(id,teamId,(ArenaAvatarRole)role,shadow.GetComponent<Renderer>(),core.GetComponent<Renderer>(),facing,sponsor);
            var statusAnchor=new GameObject("StatusAnchor").transform;statusAnchor.SetParent(root.transform,false);statusAnchor.localPosition=new Vector3(0,1.65f,0);root.AddComponent<ArenaWorldStatusPresenter>().Configure(id,teamId,arenaCamera,statusAnchor);
            return root;
        }

        private GameObject CreateShipProxy(string id,string sponsorId,int role,int slot,string teamId,Material hullMaterial,Color accent)
        {
            var root=new GameObject(id);root.transform.SetParent(airspaceRoot,false);root.transform.localScale=ShipScale(role,slot);
            var hull=Part("Hull",slot==0?PrimitiveType.Cube:slot==1?PrimitiveType.Sphere:PrimitiveType.Cylinder,root.transform,Vector3.zero,slot==0?new Vector3(1.15f,.34f,1.7f):slot==1?new Vector3(.78f,.55f,.95f):new Vector3(1.8f,.46f,2.3f),hullMaterial);
            Part("WingL",PrimitiveType.Cube,root.transform,new Vector3(-.82f,0,.05f),new Vector3(.72f,.07f,.78f),hullMaterial);
            Part("WingR",PrimitiveType.Cube,root.transform,new Vector3(.82f,0,.05f),new Vector3(.72f,.07f,.78f),hullMaterial);
            var drive=Part("Drive",PrimitiveType.Cube,root.transform,new Vector3(0,0,.92f),new Vector3(.36f,.18f,.18f),ArenaVisualTheme.Emissive(accent,2.8f));
            drive.AddComponent<ArenaSemanticMotion>().Configure(new Vector3(0,.06f,0),new Vector3(0,slot==0?9f:-13f,0),.7f,role*.12f+slot*.2f);
            var sponsor=new GameObject("SponsorAnchor").transform;sponsor.SetParent(root.transform,false);sponsor.localPosition=new Vector3(0,.4f,0);
            root.AddComponent<ArenaShipProxyIdentity>().Configure(id,sponsorId,teamId,slot==0?ArenaShipClass.Escort:slot==1?ArenaShipClass.Specialist:ArenaShipClass.Capital,hull.GetComponent<Renderer>(),drive.GetComponent<Renderer>(),sponsor);
            return root;
        }

        private void CreateFrontBeacon(string id,Color accent,float x)
        {
            var z=FrontZ(id);Part($"Guardpost_{id}_{x}",PrimitiveType.Cylinder,surfaceRoot,new Vector3(x,.5f,z),new Vector3(.62f,1.3f,.62f),MaterialFor(ArenaVisualTheme.Structure));
            var crown=Part($"GuardpostCrown_{id}_{x}",PrimitiveType.Sphere,surfaceRoot,new Vector3(x,1.82f,z),new Vector3(.56f,.22f,.56f),ArenaVisualTheme.Emissive(accent,1.8f));
            crown.AddComponent<ArenaSemanticMotion>().Configure(new Vector3(0,.035f,0),new Vector3(0,15f,0),.42f,x*.07f);
        }

        private static GameObject Part(string name,PrimitiveType type,Transform parent,Vector3 localPosition,Vector3 localScale,Material material)
        {
            var value=GameObject.CreatePrimitive(type);value.name=name;value.transform.SetParent(parent,false);value.transform.localPosition=localPosition;value.transform.localScale=localScale;value.GetComponent<Renderer>().sharedMaterial=material;return value;
        }

        private void ApplyFrame()
        {
            var frame=replay.CurrentFrame;
            foreach(var actor in frame.actors)
            {
                var position=new Vector3(actor.x,1.6f,actor.z);avatars[actor.actorId].transform.position=position;
                var pair=wings[actor.actorId];pair[0].transform.position=position+new Vector3(-.8f,1.8f,.35f);pair[1].transform.position=position+new Vector3(.8f,1.45f,-.3f);
                previews[actor.actorId].SetPositions(new[]{position+Vector3.up*.1f,new Vector3(actor.targetX,1.7f,actor.targetZ)});
            }
            var scores=string.Join("   ",frame.fronts.Select(front=>$"{front.frontId.ToUpperInvariant()}  A {front.teamAScore} : {front.teamBScore} B"));
            frontScoreText.text=scores;resourceText.text=$"COMPUTE {frame.resources.compute}   STORAGE {frame.resources.storage}   ENERGY {frame.resources.energy}   BANDWIDTH {frame.resources.bandwidth}";
            replayText.text=$"REPLAY  PULSE {frame.pulse}/6  //  ORBIT {frame.orbit}/3  //  EVENT {replay.EventCursor}/25";replaySlider.SetValueWithoutNotify(replay.FrameCursor);
            ApplyWhy(frame);
            var baseStatus=replay.IsComplete?(replay.FinalAgreement?"COMPLETE // AUTHORITY AGREES":"DIVERGENCE // RECOVERY REQUIRED"):$"PLAYBACK // {frame.stateHash}";matchStatusText.text=accessibilityProofMode?"A11Y // GRAYSCALE // REDUCED MOTION // MUTED // SUBTITLES":baseStatus;
        }

        public void SelectWhyFront(int index){selectedWhyFront=Mathf.Clamp(index,0,2);if(IsInitialized)ApplyWhy(replay.CurrentFrame);}
        public void ToggleWhyDetail(){showWhyDetail=!showWhyDetail;if(IsInitialized)ApplyWhy(replay.CurrentFrame);}
        public void SetWhyDetail(bool enabled){showWhyDetail=enabled;if(IsInitialized)ApplyWhy(replay.CurrentFrame);}
        public void SetPilotEmbodimentProofMode(string state)
        {
            if(!IsInitialized)Initialize();
            if(state=="OFF"){ApplyFrame();return;}
            matchStatusText.text="PILOT EMBODIMENT // PLAYABLE // EXPRESSIVE HOOKS // INTERNAL ONLY";
            resourceText.text="RED EXPRESSIVE 3D // BLUE · GREEN · FALKA · CC IDENTITY-SAFE PLAYABLE FALLBACKS";
            frontScoreText.text="VANGUARD  CONTROLLER  SUPPORT  CARRY  ROAMER // SHAPE + LABEL + SPONSOR PROXIMITY";
            if(state=="DISTRESS_RETURN")
            {
                var distress=wings["avatar:a:2"][1];distress.transform.localScale*=.45f;distress.transform.position+=new Vector3(0,-1.2f,0);
                var returning=wings["avatar:a:3"][0];returning.transform.position+=new Vector3(0,2.8f,-1.5f);
                whyText.text="DISTRESS // TELEMETRY PICKET DISABLED // CAPTION + CONTOUR // NO CIVILIAN-DEATH CLAIM";
                whyDetailText.gameObject.SetActive(true);whyDetailText.text="RETURN // CANON ARCHIVE ARK follows a visible recall route.\nShip Card, source ID, sponsor, and history persist; only the Arena manifestation changes state.";
            }
            else
            {
                whyText.text="FORMATION // SCREEN + SIGNAL MESH remain readable at gameplay camera distance";
                whyDetailText.gameObject.SetActive(true);whyDetailText.text="Event-driven hooks: idle · movement · Skill VFX · sponsor interaction · disable/recall · caption identity.\nNo animation, VFX, audio, or fallback can alter authoritative state.";
            }
        }
        public void SetFoundationEmbodimentProofMode(string wave, string state)
        {
            if(!IsInitialized)Initialize();
            if(state=="OFF"){ApplyFrame();return;}
            var waveTwo=wave=="WAVE_TWO";
            matchStatusText.text=$"FOUNDATION EMBODIMENT // {(waveTwo?"WAVE TWO":"WAVE THREE")} // INTERNAL PLAYABLE FALLBACKS";
            resourceText.text=waveTwo?"ARUELIA TRELLIS QUEUED // THORSON · UMI · WULAN · BELLA SAME-IDENTITY FALLBACKS":"BO + M.O.T.H.E.R. TRELLIS QUEUED // DOMINA · CHESSY · LUMI SAME-IDENTITY FALLBACKS";
            frontScoreText.text="ACTIVE DENSITY 10 AVATARS + 20 SHIPS // CATALOG 15 + 30 // SHAPE · LABEL · ROLE · SPONSOR";
            foreach(var pair in wings.Values)
            {
                pair[0].transform.localRotation=Quaternion.Euler(0,45,0);
                pair[1].transform.localRotation=Quaternion.Euler(90,0,45);
            }
            if(state=="AGGREGATE")
            {
                whyText.text="AGGREGATE // 15 SOURCE AVATARS · 30 SOURCE SHIPS // NO SILENT IDENTITY SUBSTITUTION";
                whyDetailText.gameObject.SetActive(true);whyDetailText.text="Maximum live match density remains ten Avatars and twenty manifested Ships.\nEvery absent, restricted, pending, or rejected model resolves to its own labeled Card/role silhouette; legal events and hashes are unchanged.";
            }
            else
            {
                whyText.text="SILHOUETTE // FORMATION + SPONSOR PROXIMITY READ WITHOUT COLOR OR MODEL DETAIL";
                whyDetailText.gameObject.SetActive(true);whyDetailText.text="Idle · movement · Skill · Formation · distress · recall · return hooks are event-derived.\nPrepared/Trellis assets may replace only the presentation package for the same source Card ID.";
            }
        }
        public void SetScaleFantasyProofMode(string formation)
        {
            if(!IsInitialized)Initialize();
            if(formation=="OFF")
            {
                foreach(var actor in replay.CurrentFrame.actors){var role=RoleIndex(actor.actorId);avatars[actor.actorId].transform.localScale=RoleScale(role);var pair=wings[actor.actorId];pair[0].transform.localScale=ShipScale(role,0);pair[1].transform.localScale=ShipScale(role,1);}
                ApplyFrame();return;
            }
            foreach(var actor in replay.CurrentFrame.actors)
            {
                var role=RoleIndex(actor.actorId);var avatar=avatars[actor.actorId];var pair=wings[actor.actorId];avatar.transform.localScale=RoleScale(role)*1.55f;pair[0].transform.localScale=ShipScale(role,0)*.48f;pair[1].transform.localScale=ShipScale(role,1)*.48f;
                var center=avatar.transform.position;if(formation=="SCREEN"){pair[0].transform.position=center+new Vector3(-1.1f,2.7f,.45f);pair[1].transform.position=center+new Vector3(1.1f,2.45f,-.35f);}else{pair[0].transform.position=center+new Vector3(-1.55f,3.05f,.7f);pair[1].transform.position=center+new Vector3(1.55f,2.75f,-.65f);}
            }
            matchStatusText.text="SCALE FANTASY // COLOSSAL AVATARS + CIVILIZATION SHIPS AS SOPHISTICATED DRONES";
            frontScoreText.text=$"{formation} // AVATAR · SPONSOR · SHIP SILHOUETTE READ AT GAMEPLAY CAMERA";
            resourceText.text="RELATIVE SCALE METAPHOR ONLY // NO CANON METERS ASSERTED";
            whyText.text="SHIPS REMAIN NAMED CIVILIZATION PARTNERS — NEVER DISPOSABLE PROJECTILES";whyDetailText.gameObject.SetActive(true);whyDetailText.text="Screen uses a close protective arc; Signal Mesh spreads distinct silhouettes around the sponsor.\nScale, formation, animation, and camera remain presentation-only and cannot change authoritative events.";
        }
        public void SetCinematicRevealProofMode(string state)
        {
            if(!IsInitialized)Initialize();
            if(state=="OFF"){ApplyFrame();return;}
            var reduced=state=="REDUCED_MOTION";matchStatusText.text=$"REVEAL // {state} // 1.25s FOUNDATION CADENCE // SKIPPABLE";
            resourceText.text=reduced?"STATIC INTENT LINES + CAPTIONS // EVENT TIMING UNCHANGED":"ANTICIPATION → SIMULTANEOUS RESOLVE → IMPACT → CAUSAL TURNING POINT";
            frontScoreText.text="TARGET AREAS + TIMING BANDS REMAIN ABOVE VFX // HIGH-SALIENCE EFFECTS ≤ 2 PER FRONT";
            foreach(var line in previews.Values){line.startWidth=reduced?.11f:.16f;line.endWidth=reduced?.04f:.035f;line.enabled=true;}
            whyDetailText.gameObject.SetActive(true);
            if(state=="TURNING_POINT"){whyText.text="TURNING POINT // ARTIFACT SWUNG AFTER A VISIBLE BANDWIDTH CONSTRAINT";whyDetailText.text="FACT: recorded contributions and prior event hashes explain the swing.\nOPTION: replay from anticipation or skip directly to this stable result.";}
            else if(state=="RESOLVE"){whyText.text="RESOLVE // DODGE · COLLISION · INTERCEPT SHARE ONE ORDERED EVENT SEQUENCE";whyDetailText.text="Presentation may compress or skip animation, but cannot reorder, omit, or invent authority events.";}
            else{whyText.text="ANTICIPATION // PUBLIC INTENT + TARGET AREA + TIMING BAND";whyDetailText.text="Exact enemy Orders remain hidden until Reveal; every visible line comes from permitted public or own-seat information.";}
        }
        public void SkipReveal(){PlayToEndImmediate();SetCinematicRevealProofMode("TURNING_POINT");}
        public void RestagePulse(int pulse){if(!IsInitialized)Initialize();Pause();replay.Reset();for(var index=0;index<Mathf.Max(0,pulse);index++)replay.StepPulse();ApplyFrame();SetCinematicRevealProofMode("ANTICIPATION");}
        public void SetSponsorBondProofMode(string beat, bool reducedMotion=false)
        {
            if(!IsInitialized)Initialize();ApplyFrame();
            if(beat=="OFF")return;
            var actorId="avatar:a:2";var avatar=avatars[actorId];var ship=wings[actorId][0];var origin=avatar.transform.position+new Vector3(-.8f,1.8f,.35f);
            matchStatusText.text=$"SPONSOR BOND // {beat} // EVENT-DERIVED // SKIPPABLE";frontScoreText.text="TELEMETRY PICKET · BLUE // SOURCE ID + SPONSOR + STATE + RETURN ROUTE REMAIN VISIBLE";resourceText.text=reducedMotion?"REDUCED MOTION // STATIC CONTOUR + CAPTION + AUDIO OPTIONAL":"AUDIO MOTIF + CONTOUR + CAPTION // NEVER AUDIO-ONLY";
            if(beat=="LAUNCH")ship.transform.position=reducedMotion?origin:origin+new Vector3(0,2.4f,0);
            else if(beat=="CLUTCH")ship.transform.position=reducedMotion?origin:new Vector3(0,3.2f,FrontZ("artifact"));
            else if(beat=="DISTRESS"){ship.transform.position=origin+new Vector3(0,reducedMotion?-.3f:-1.4f,0);ship.transform.localScale*=.55f;}
            else if(beat=="RECALL")ship.transform.position=origin+new Vector3(reducedMotion?-.8f:-2.6f,reducedMotion?.4f:1.8f,0);
            else if(beat=="RETURN")ship.transform.position=origin+new Vector3(0,reducedMotion?.6f:2.2f,0);
            whyText.text=$"{beat} // EVENT HASH + SHIP CARD + SPONSOR + FORMATION + RESOURCE COST";whyDetailText.gameObject.SetActive(true);whyDetailText.text=beat=="DISTRESS"?"The Arena manifestation is disabled and recalled; no civilian-death or source-Ship destruction claim is made.":"Post-match story cites this recorded beat. Presentation expresses state and relationship context but never invents emotion or canon.";
        }
        public void SkipSponsorBeat(){SetSponsorBondProofMode("RETURN",true);}
        public void SetFormationProofMode(ArenaFormationKind kind,bool reducedMotion=false)
        {
            if(!IsInitialized)Initialize();ApplyFrame();var descriptor=ArenaFormationChoreography.Describe(kind);
            foreach(var actor in replay.CurrentFrame.actors){var center=avatars[actor.actorId].transform.position;var pair=wings[actor.actorId];pair[0].transform.position=center+descriptor.Offsets[0];pair[1].transform.position=center+descriptor.Offsets[2];if(!reducedMotion){pair[0].transform.localRotation=Quaternion.Euler(0,-18,0);pair[1].transform.localRotation=Quaternion.Euler(0,18,0);}}
            matchStatusText.text=$"FORMATION // {kind.ToString().ToUpperInvariant()} // {(reducedMotion?"POSE-ONLY FALLBACK":"ACCEPTED TRANSITION")}";frontScoreText.text=$"SHAPE: {descriptor.Shape.ToUpperInvariant()} // TARGETING: {descriptor.Targeting.ToUpperInvariant()}";resourceText.text=$"RESOURCE: {descriptor.ResourceFeedback.ToUpperInvariant()} // FAILURE: {descriptor.FailureFeedback.ToUpperInvariant()}";whyText.text="FORMATION READS FROM SPACING + MOVEMENT BEFORE LABEL";whyDetailText.gameObject.SetActive(true);whyDetailText.text="High-density Wings retain sponsor anchors and separation. If command fails, ships keep the last legal pose and show resource/glyph feedback; authority is unchanged.";
        }
        public void SetAudioVisualProofMode()
        {
            if(!IsInitialized)Initialize();matchStatusText.text="AUDIO ↔ VISUAL SYNC // 10 EVENT FAMILIES // DETERMINISTIC REPLAY";frontScoreText.text="RESOURCE · COMMAND · LAUNCH · FORMATION · HIT · DISABLE · SCORE · WARNING · TURNING POINT";resourceText.text="INDEPENDENT BUSES + CAPTIONS // REVEAL/WHY DUCK 9dB // AUDIO NEVER SOLE CARRIER";whyText.text="EVERY CUE HAS COMPLEMENTARY SHAPE/TEXT/STATUS";whyDetailText.gameObject.SetActive(true);whyDetailText.text="Audio cues use zero presentation offset from their authoritative event. Muting, captions, and bus controls preserve complete tactical meaning.";
        }
        public void SetTutorialProofMode(ArenaTutorialLesson lesson)
        {
            if(!IsInitialized)Initialize();var descriptor=ArenaTutorialJourney.Describe(lesson);matchStatusText.text=$"FIRST MATCH // {lesson.ToString().ToUpperInvariant()} // SECTION {((int)lesson)+1}/6 // SKIP OR REPLAY";frontScoreText.text=$"OBJECTIVE: {descriptor.Objective.ToUpperInvariant()}";resourceText.text=$"GHOST: {descriptor.GhostPreview.ToUpperInvariant()} // PREVENT: {descriptor.ErrorPrevention.ToUpperInvariant()}";whyText.text=descriptor.WhyLink.ToUpperInvariant();whyDetailText.gameObject.SetActive(true);whyDetailText.text=$"SPOTLIGHT: {descriptor.Spotlight}\nWORKED EXAMPLE: {descriptor.WorkedExample}\nSIGNATURE MOMENT: {descriptor.Celebration}";
        }
        public void SetResourceFailureProofMode(ArenaResourceKind resource)
        {
            if(!IsInitialized)Initialize();var label=resource.ToString().ToUpperInvariant();matchStatusText.text=$"RESOURCE FAILURE // {label} // LEGAL DEGRADED BEHAVIOR";frontScoreText.text=resource switch{ArenaResourceKind.Compute=>"ADVANCED ROUTINES SUSPEND // BASIC AUTONOMY CONTINUES",ArenaResourceKind.Storage=>"REBUILD/RETENTION BLOCKED // HISTORY REMAINS",ArenaResourceKind.Energy=>"ACTION/SHIELDS/REPAIR STALL // THINKING REMAINS",_=>"REMOTE COMMANDS FAIL // LOCAL AUTONOMY CONTINUES"};resourceText.text=$"{label[0]}! // GLYPH + SHAPE + TEXT + OPTIONAL AUDIO";whyText.text=$"WHY {label} FAILED // COST + CAPACITY + SUSPENDED CONSEQUENCE";whyDetailText.gameObject.SetActive(true);whyDetailText.text="The preview shows this consequence before Lock. Failure never changes hidden orders or simulation rules; it exposes the next legal recovery choice.";
        }
        public void SetDebriefProofMode()
        {
            if(!IsInitialized)Initialize();var summary=ArenaDebriefExperience.FoundationFixture();PlayToEndImmediate();matchStatusText.text="RETURN LESSON // MATCH COMPLETE // EMOTIONAL CLOSURE + NEXT EXPERIMENT";frontScoreText.text="TURNING POINT · FRONT SWING · RESOURCE FAILURE · FORMATION · SPONSOR RETURN";resourceText.text=$"EPISODE {summary.EpisodeStatus} // REMATCH {summary.QuickRematchInteractions} INTERACTIONS";whyText.text="STRATEGIC LESSON // "+summary.StrategicLesson;whyDetailText.gameObject.SetActive(true);whyDetailText.text=$"EVIDENCE: {summary.Items[0].ReplayEvidence} · {summary.Items[2].ReplayEvidence} · {summary.Items[4].ReplayEvidence}\nNEXT: {summary.NextExperiment}\nPROVENANCE: {summary.Provenance}";
        }
        public void SetAAPolishProofMode(string mode)
        {
            if(!IsInitialized)Initialize();ClearProofVfx();if(proxyProofCapital!=null)proxyProofCapital.SetActive(false);ApplyFrame();whyDetailText.gameObject.SetActive(true);
            if(mode=="OFF"){whyDetailText.gameObject.SetActive(showWhyDetail);return;}
            if(mode=="MOTION")
            {
                var intents=(ArenaMotionIntent[])Enum.GetValues(typeof(ArenaMotionIntent));var index=0;
                foreach(var value in avatars.Values){var motion=value.GetComponent<ArenaSemanticMotion>()??value.AddComponent<ArenaSemanticMotion>();motion.Configure(Vector3.zero,Vector3.zero,.5f,index*.07f);motion.Play(intents[index++%intents.Length]);}
                foreach(var pair in wings.Values)foreach(var value in pair){var motion=value.GetComponent<ArenaSemanticMotion>()??value.AddComponent<ArenaSemanticMotion>();motion.Configure(Vector3.zero,Vector3.zero,.5f,index*.07f);motion.Play(intents[index++%intents.Length]);}
                matchStatusText.text="SEMANTIC MOTION // 17 INTENTS // SKIPPABLE // AUTHORITY NEVER WAITS";frontScoreText.text="SELECT · COMMIT · LAUNCH · MOVE · ATTACK · HIT · SHIELD · DISABLE · RECALL · REPAIR · SCORE";resourceText.text="EACH INTENT: DURATION + INTERRUPTIBILITY + COMPLETION STATE + REDUCED-MOTION FALLBACK";whyText.text="SKIP OR ACCELERATE → SAME STABLE RESULT";whyDetailText.text="Animation consumes already-authoritative events. Completion state remains legible through pose, glyph, path, score, or status when motion is disabled.";return;
            }
            if(mode=="VFX"||mode=="VFX_LOW")
            {
                if(proofVfxPool==null){var root=new GameObject("AA_VFX_POOL");root.transform.SetParent(surfaceRoot,false);proofVfxPool=root.AddComponent<ArenaVfxPool>();}
                var low=mode=="VFX_LOW";proofVfxPool.Configure(low?ArenaVfxQuality.Low:ArenaVfxQuality.High,low);var families=(ArenaVfxFamily[])Enum.GetValues(typeof(ArenaVfxFamily));
                for(var index=0;index<families.Length;index++){var row=index/6;var column=index%6;proofVfx.Add(proofVfxPool.Acquire(families[index],new Vector3(-6.25f+column*2.5f,1.1f,4.5f-row*4.4f)));}
                matchStatusText.text=$"AA VFX LIBRARY // 17 SEMANTIC FAMILIES // {(low?"LOW EFFECTS":"HIGH")}";frontScoreText.text="GEOMETRY TELEGRAPH + GLYPH + SHAPE SURVIVE WITHOUT PARTICLES";resourceText.text="COMPUTE · STORAGE · ENERGY · BANDWIDTH EACH KEEP DISTINCT VISUAL GRAMMAR";whyText.text="POOLED // QUALITY-TIERED // MAX 36 ELEMENTS PER HIGH EFFECT";whyDetailText.text="Targeting, timing, structure state, and score never depend on particles. Decorative density is the first thing removed.";return;
            }
            if(mode=="ROSTER")
            {
                SetFoundationEmbodimentProofMode("WAVE_THREE","AGGREGATE");matchStatusText.text="FOUNDATION ROSTER // 15 AVATARS // 15 DISTINCT SILHOUETTE KEYS + SIGNATURE MOMENTS";whyDetailText.text="All Arena records retain source Card IDs. Red uses the canonical rig; remaining records explicitly declare approved pilot proxy or same-identity fallback state. No fallback impersonates another Avatar.";return;
            }
            if(mode=="FLEET")
            {
                SetShipProxyProofMode(true);matchStatusText.text="FOUNDATION FLEET // 30 SHIPS // 10+ SILHOUETTE FAMILIES // THREE CLASSES";frontScoreText.text="ESCORT · SPECIALIST · CAPITAL // LINEAGE + C/S/E/B + LEARNING HOOK";resourceText.text="SPONSOR ANCHOR + PROPULSION + FORMATION + DAMAGE + DISABLE + RECALL";whyText.text="EVERY SHIP RECORD TRACES TO A HAPA NODE/CAPABILITY CARD";whyDetailText.text="The live match renders twenty manifestations. The authored fleet registry contains thirty sourced Ship projections with distinct lineage, resource profiles, and recovery-oriented learning hooks.";return;
            }
            if(mode=="UI")
            {
                matchStatusText.text="AA UI + CARD GRAMMAR // 14 SURFACES // RESPONSIVE INPUT PARITY";frontScoreText.text="MUSTER · PLAN · C/S/E/B · SCORE · COOLDOWN · WHY · REPLAY · RETURN · LEARN";resourceText.text="CANON · SOFT · SCAFFOLD · GENERATED · PERSPECTIVE · DISPUTED · DEPRECATED";whyText.text="SOURCE CARD + PROVENANCE + STATUS REMAIN INSPECTABLE";whyDetailText.text="Minimum body size 16 px at 1600×900. Layout uses protected safe areas and stable anchors across keyboard, controller, and touch. Legacy font-atlas migration remains a known production risk.";return;
            }
            if(mode=="ENVIRONMENT")
            {
                matchStatusText.text="THREE FRONT IDENTITIES // FUNCTION + HISTORY + RESOURCE SIGNATURE";frontScoreText.text="FORGE: VALIDATE/ENERGY  ·  ARTIFACT: OBSERVE/COMPUTE+BANDWIDTH  ·  ARCHIVE: PRESERVE/STORAGE";resourceText.text="ROTATION CORRIDORS + QUIET ZONES + CLEAN OBJECTIVE ENVELOPES";whyText.text="BACKGROUND LIFE DEGRADES BEFORE NAVIGATION OR TELEGRAPH READABILITY";whyDetailText.text="Forge uses angular vents; Artifact uses concentric decision geometry; Archive uses layered memory stacks. Low-amplitude background life remains outside the 2.5m+ objective clearance.";return;
            }
        }
        private void ClearProofVfx(){if(proofVfxPool==null)return;foreach(var value in proofVfx)proofVfxPool.Release(value);proofVfx.Clear();}
        private void ApplyWhy(ArenaGreyboxFrame frame)
        {
            var front=frame.fronts[Mathf.Clamp(selectedWhyFront,0,frame.fronts.Length-1)];whyText.text=$"WHY {front.frontId.ToUpperInvariant()} // {front.whyPrimary}";
            var a=front.teamA;var b=front.teamB;whyDetailText.gameObject.SetActive(showWhyDetail);whyDetailText.text=$"TEAM A  Avatar {a.avatarControl} + Fleet {a.fleetPressure} + Objective {a.objectiveControl} + Structure {a.structureState} + Cards {a.cardModifier} = {front.teamAScore}\nTEAM B  Avatar {b.avatarControl} + Fleet {b.fleetPressure} + Objective {b.objectiveControl} + Structure {b.structureState} + Cards {b.cardModifier} = {front.teamBScore}\n{front.sourceStatus} // {front.whyDetail}";whyDetailButton.GetComponentInChildren<Text>().text=showWhyDetail?"LESS":"DETAIL";
        }

        private void CreateMaterials(){teamA=ArenaVisualTheme.Lit(ArenaVisualTheme.TeamA,.36f,.7f);teamB=ArenaVisualTheme.Lit(ArenaVisualTheme.TeamB,.36f,.7f);shipA=ArenaVisualTheme.Lit(ArenaVisualTheme.ShipA,.58f,.78f);shipB=ArenaVisualTheme.Lit(ArenaVisualTheme.ShipB,.58f,.78f);previewA=ArenaVisualTheme.Emissive(ArenaVisualTheme.TeamA,2f);previewB=ArenaVisualTheme.Emissive(ArenaVisualTheme.TeamB,2f);}
        private void CreateMaterialColors(){ApplyMaterialColor(teamA,ArenaVisualTheme.TeamA);ApplyMaterialColor(teamB,ArenaVisualTheme.TeamB);ApplyMaterialColor(shipA,ArenaVisualTheme.ShipA);ApplyMaterialColor(shipB,ArenaVisualTheme.ShipB);ApplyMaterialColor(previewA,ArenaVisualTheme.TeamA);ApplyMaterialColor(previewB,ArenaVisualTheme.TeamB);}
        private static void ApplyMaterialColor(Material material,Color color){material.color=color;if(material.HasProperty("_BaseColor"))material.SetColor("_BaseColor",color);}
        private static Material MaterialFor(Color color){var shader=Shader.Find("Universal Render Pipeline/Lit")??Shader.Find("Standard");var material=new Material(shader){color=color};if(material.HasProperty("_BaseColor"))material.SetColor("_BaseColor",color);return material;}
        private static int RoleIndex(string actorId){var token=actorId.Substring(actorId.LastIndexOf(':')+1);return Mathf.Clamp(int.TryParse(token,out var value)?value-1:0,0,4);}
        private static PrimitiveType RolePrimitive(int role)=>role switch{0=>PrimitiveType.Cube,1=>PrimitiveType.Cylinder,2=>PrimitiveType.Capsule,3=>PrimitiveType.Cube,_=>PrimitiveType.Sphere};
        private static Vector3 RoleScale(int role)=>role switch{0=>new Vector3(1.25f,1.25f,1.05f),1=>new Vector3(.72f,2f,.72f),2=>new Vector3(1.05f,1.5f,1.05f),3=>new Vector3(.68f,1.85f,.88f),_=>new Vector3(.95f,1.05f,.95f)};
        private static PrimitiveType ShipPrimitive(int role,int slot)=>((role+slot)%3) switch{0=>PrimitiveType.Cube,1=>PrimitiveType.Sphere,_=>PrimitiveType.Cylinder};
        private static Vector3 ShipScale(int role,int slot)=>slot==0?new Vector3(.65f+role*.06f,.2f,.95f-role*.05f):slot==1?new Vector3(.32f+role*.035f,.32f,.32f+role*.04f):new Vector3(.82f,.62f,1.05f);
        private static float FrontZ(string id)=>id=="forge"?6f:id=="archive"?-6f:0f;
    }
}
