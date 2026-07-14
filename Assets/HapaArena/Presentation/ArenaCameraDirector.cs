using System;
using System.Collections;
using UnityEngine;

namespace Hapa.Arena.Presentation
{
    public enum ArenaCameraRig { TacticalOverview, FrontFocus, ActorInspect, Reveal, Muster, Debrief }
    public enum ArenaCameraMode { Director, Manual, FrontLock }
    public enum ArenaCameraEvent { Selection,PredictedConflict,CrossFrontRotation,ScoreSwing,CapitalLaunch,Ultimate,CoreThreat,SimultaneousCritical }

    public readonly struct ArenaCameraPose
    {
        public ArenaCameraPose(Vector3 position,Vector3 euler,float fieldOfView,float durationSeconds)
        {Position=position;Euler=euler;FieldOfView=fieldOfView;DurationSeconds=durationSeconds;}
        public Vector3 Position{get;}
        public Vector3 Euler{get;}
        public float FieldOfView{get;}
        public float DurationSeconds{get;}
    }

    /// <summary>Event-aware presentation camera. Never owns match state or event ordering.</summary>
    [DisallowMultipleComponent]
    public sealed class ArenaCameraDirector : MonoBehaviour
    {
        [SerializeField] private Camera arenaCamera;
        [SerializeField] private ArenaCameraRig currentRig=ArenaCameraRig.TacticalOverview;
        [SerializeField] private bool reducedMotion;
        [SerializeField] private ArenaCameraMode mode=ArenaCameraMode.Director;
        [SerializeField] private string lockedFront="artifact";
        private Coroutine transition;

        public ArenaCameraRig CurrentRig=>currentRig;
        public bool ReducedMotion=>reducedMotion;
        public bool IsTransitioning=>transition!=null;
        public ArenaCameraMode Mode=>mode;

        public void Configure(Camera camera)
        {
            arenaCamera=camera;Validate();ApplyImmediate(Pose(ArenaCameraRig.TacticalOverview));
        }

        public void Validate()
        {
            if(arenaCamera==null)throw new InvalidOperationException("Arena Camera Director requires a Camera.");
        }

        public void SetReducedMotion(bool value)
        {
            reducedMotion=value;if(value&&transition!=null){StopCoroutine(transition);transition=null;ApplyImmediate(Pose(currentRig));}
        }

        public void SelectRig(ArenaCameraRig rig,string frontId="artifact")
        {
            Validate();currentRig=rig;var pose=Pose(rig,frontId);
            if(transition!=null){StopCoroutine(transition);transition=null;}
            if(reducedMotion||pose.DurationSeconds<=0f){ApplyImmediate(pose);return;}
            transition=StartCoroutine(TransitionTo(pose));
        }

        public void UserOverride()
        {
            if(transition!=null){StopCoroutine(transition);transition=null;}mode=ArenaCameraMode.Manual;
        }

        public void SetMode(ArenaCameraMode value,string frontId="artifact"){mode=value;lockedFront=frontId;if(value==ArenaCameraMode.FrontLock)SelectRig(ArenaCameraRig.FrontFocus,frontId);}
        public bool FrameEvent(ArenaCameraEvent value,string frontId="artifact")
        {
            if(mode==ArenaCameraMode.Manual)return false;if(mode==ArenaCameraMode.FrontLock){SelectRig(ArenaCameraRig.FrontFocus,lockedFront);return true;}
            var rig=value switch{ArenaCameraEvent.Selection=>ArenaCameraRig.ActorInspect,ArenaCameraEvent.PredictedConflict=>ArenaCameraRig.FrontFocus,ArenaCameraEvent.CrossFrontRotation=>ArenaCameraRig.TacticalOverview,ArenaCameraEvent.ScoreSwing=>ArenaCameraRig.FrontFocus,ArenaCameraEvent.CapitalLaunch=>ArenaCameraRig.ActorInspect,ArenaCameraEvent.Ultimate=>ArenaCameraRig.Reveal,ArenaCameraEvent.CoreThreat=>ArenaCameraRig.FrontFocus,ArenaCameraEvent.SimultaneousCritical=>ArenaCameraRig.TacticalOverview,_=>ArenaCameraRig.TacticalOverview};SelectRig(rig,frontId);return true;
        }
        public static int Priority(ArenaCameraEvent value)=>value switch{ArenaCameraEvent.CoreThreat=>100,ArenaCameraEvent.SimultaneousCritical=>95,ArenaCameraEvent.ScoreSwing=>80,ArenaCameraEvent.Ultimate=>70,ArenaCameraEvent.CapitalLaunch=>60,ArenaCameraEvent.PredictedConflict=>50,ArenaCameraEvent.CrossFrontRotation=>40,_=>20};

        public static ArenaCameraPose Pose(ArenaCameraRig rig,string frontId="artifact")
        {
            var frontZ=frontId=="forge"?6f:frontId=="archive"?-6f:0f;
            return rig switch
            {
                ArenaCameraRig.FrontFocus => new ArenaCameraPose(new Vector3(0,15f,frontZ-17f),new Vector3(37f,0f,0f),42f,.55f),
                ArenaCameraRig.ActorInspect => new ArenaCameraPose(new Vector3(-5.5f,9.5f,frontZ-11.5f),new Vector3(31f,-18f,0f),38f,.5f),
                ArenaCameraRig.Reveal => new ArenaCameraPose(new Vector3(0,17.2f,-19.2f),new Vector3(37f,0f,0f),43f,.45f),
                ArenaCameraRig.Muster => new ArenaCameraPose(new Vector3(0,20f,-24f),new Vector3(39f,0f,0f),48f,.55f),
                ArenaCameraRig.Debrief => new ArenaCameraPose(new Vector3(0,18.5f,-21f),new Vector3(38f,0f,0f),45f,.55f),
                _ => new ArenaCameraPose(new Vector3(0,19.5f,-22.5f),new Vector3(39f,0f,0f),46f,.55f)
            };
        }

        private IEnumerator TransitionTo(ArenaCameraPose target)
        {
            var startPosition=arenaCamera.transform.position;var startRotation=arenaCamera.transform.rotation;var startFov=arenaCamera.fieldOfView;var elapsed=0f;
            while(elapsed<target.DurationSeconds)
            {
                elapsed+=Time.unscaledDeltaTime;var t=Mathf.Clamp01(elapsed/target.DurationSeconds);var eased=1f-Mathf.Pow(1f-t,3f);
                arenaCamera.transform.position=Vector3.LerpUnclamped(startPosition,target.Position,eased);
                arenaCamera.transform.rotation=Quaternion.SlerpUnclamped(startRotation,Quaternion.Euler(target.Euler),eased);
                arenaCamera.fieldOfView=Mathf.LerpUnclamped(startFov,target.FieldOfView,eased);yield return null;
            }
            ApplyImmediate(target);transition=null;
        }

        private void ApplyImmediate(ArenaCameraPose pose)
        {
            arenaCamera.transform.position=pose.Position;arenaCamera.transform.rotation=Quaternion.Euler(pose.Euler);arenaCamera.fieldOfView=pose.FieldOfView;
        }
    }
}
