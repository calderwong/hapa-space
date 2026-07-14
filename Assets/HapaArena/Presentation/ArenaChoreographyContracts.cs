using System;
using System.Collections.Generic;
using UnityEngine;

namespace Hapa.Arena.Presentation
{
    public enum ArenaFormationKind { Spearhead, Screen, Halo, SignalMesh, Convoy, SplitWing }
    public readonly struct ArenaFormationDescriptor
    {
        public readonly ArenaFormationKind Kind;public readonly string Shape,Targeting,ResourceFeedback,FailureFeedback;public readonly Vector3[] Offsets;
        public ArenaFormationDescriptor(ArenaFormationKind kind,string shape,string targeting,string resource,string failure,params Vector3[] offsets){Kind=kind;Shape=shape;Targeting=targeting;ResourceFeedback=resource;FailureFeedback=failure;Offsets=offsets;}
    }
    public static class ArenaFormationChoreography
    {
        public static ArenaFormationDescriptor Describe(ArenaFormationKind kind)=>kind switch
        {
            ArenaFormationKind.Spearhead=>new(kind,"forward wedge","pressure first","Energy pulse","wedge freezes + E!",new(-1,2.4f,.7f),new(0,2.8f,-.2f),new(1,2.4f,.7f)),
            ArenaFormationKind.Screen=>new(kind,"protective arc","intercept first","shield ring","arc breaks + B!",new(-1.3f,2.2f,.2f),new(0,2.7f,-.7f),new(1.3f,2.2f,.2f)),
            ArenaFormationKind.Halo=>new(kind,"tight orbit","sponsor synergy","Compute halo","static ring + C!",new(-.9f,2.55f,0),new(0,3f,-.65f),new(.9f,2.55f,0)),
            ArenaFormationKind.SignalMesh=>new(kind,"wide triangle","scan + relay","Bandwidth links","dashed links + B!",new(-1.65f,2.5f,.45f),new(0,3.15f,-.9f),new(1.65f,2.5f,.45f)),
            ArenaFormationKind.Convoy=>new(kind,"front/rear column","protect damaged/storage","Storage stack","rear holds + S!",new(0,2.5f,-1.1f),new(0,2.75f,0),new(0,2.35f,1.1f)),
            ArenaFormationKind.SplitWing=>new(kind,"asymmetric fork","hold + rotate","Bandwidth fork","hold marker + B!",new(-1.7f,2.45f,.2f),new(.45f,2.8f,-.6f),new(1.7f,2.45f,.4f)),
            _=>throw new ArgumentOutOfRangeException(nameof(kind),kind,null)
        };
    }

    public enum ArenaRevealPhase { Hold, Intent, Resolve, Impact, ScoreSwing, TurningPoint, Explain }
    public readonly struct ArenaRevealDescriptor
    {
        public readonly ArenaRevealPhase Phase;public readonly float Duration;public readonly string Visual,ReducedMotion;public readonly bool Skippable;
        public ArenaRevealDescriptor(ArenaRevealPhase phase,float duration,string visual,string reduced,bool skippable=true){Phase=phase;Duration=duration;Visual=visual;ReducedMotion=reduced;Skippable=skippable;}
    }
    public static class ArenaRevealChoreography
    {
        public const float FoundationDuration=1.25f;
        public static ArenaRevealDescriptor Describe(ArenaRevealPhase phase)=>phase switch
        {
            ArenaRevealPhase.Hold=>new(phase,.12f,"world hold + lock glyph","static lock glyph"),ArenaRevealPhase.Intent=>new(phase,.18f,"target geometry + timing","static target geometry"),ArenaRevealPhase.Resolve=>new(phase,.36f,"incremental simultaneous motion","start/end silhouettes"),ArenaRevealPhase.Impact=>new(phase,.14f,"one dominant consequence/front","impact glyph + caption"),ArenaRevealPhase.ScoreSwing=>new(phase,.14f,"contribution delta","instant score delta"),ArenaRevealPhase.TurningPoint=>new(phase,.14f,"camera focus + causal tag","stable focus outline"),ArenaRevealPhase.Explain=>new(phase,.17f,"Why expansion + next choice","Why expansion + next choice"),_=>throw new ArgumentOutOfRangeException(nameof(phase),phase,null)
        };
    }

    public enum ArenaSponsorBeat { LaunchAcknowledgement, Protection, ProtocolHandoff, Distress, Recall, SuccessfulHold, Recovery, Victory, Defeat }
    public readonly struct ArenaSponsorDescriptor
    {
        public readonly ArenaSponsorBeat Beat;public readonly string Visual,Caption,RecoveryMeaning;public readonly float MaximumSeconds;public readonly bool Interruptible;
        public ArenaSponsorDescriptor(ArenaSponsorBeat beat,string visual,string caption,string recovery,float max,bool interruptible){Beat=beat;Visual=visual;Caption=caption;RecoveryMeaning=recovery;MaximumSeconds=max;Interruptible=interruptible;}
    }
    public static class ArenaSponsorChoreography
    {
        public static ArenaSponsorDescriptor Describe(ArenaSponsorBeat beat)=>new(beat,beat switch{ArenaSponsorBeat.Protection=>"ship interposes",ArenaSponsorBeat.ProtocolHandoff=>"visible sponsor relay",ArenaSponsorBeat.Distress=>"contour + altitude loss",ArenaSponsorBeat.Recall=>"attributed return route",ArenaSponsorBeat.Recovery=>"verified remanifest line",_=>"avatar/ship acknowledgement"},beat.ToString().Replace("Acknowledgement"," acknowledgement"),"Manifestation state changes; Ship Card, people, source vessel, and history persist.",(beat is ArenaSponsorBeat.Distress or ArenaSponsorBeat.Recall)?.48f:.32f,true);
    }

    public enum ArenaAudioVisualEvent { Resource,Command,Launch,Formation,Hit,Disable,Score,Warning,TurningPoint,Explain }
    public readonly struct ArenaAudioVisualDescriptor
    {
        public readonly ArenaAudioVisualEvent Event;public readonly string Visual,Cue,Caption,Bus;public readonly float DuckDb,OffsetSeconds;
        public ArenaAudioVisualDescriptor(ArenaAudioVisualEvent value,string visual,string cue,string caption,string bus,float duck,float offset){Event=value;Visual=visual;Cue=cue;Caption=caption;Bus=bus;DuckDb=duck;OffsetSeconds=offset;}
    }
    public static class ArenaAudioVisualSync
    {
        public static ArenaAudioVisualDescriptor Describe(ArenaAudioVisualEvent value)=>new(value,value switch{ArenaAudioVisualEvent.Resource=>"C/S/E/B glyph + delta",ArenaAudioVisualEvent.Warning=>"shape + text warning",ArenaAudioVisualEvent.TurningPoint=>"causal focus + score delta",_=>"semantic motion + status"},"audio:"+value.ToString().ToLowerInvariant(),"["+value.ToString().ToUpperInvariant()+"]","gameplay",value is ArenaAudioVisualEvent.TurningPoint or ArenaAudioVisualEvent.Explain?-9f:-3f,0f);
    }
}
