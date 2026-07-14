using System;

namespace Hapa.Arena.Presentation
{
    public enum ArenaTutorialLesson { Movement,Skill,FleetCommand,Scoring,ResourceFailure,Withdrawal }
    public readonly struct ArenaTutorialDescriptor
    {
        public readonly ArenaTutorialLesson Lesson;public readonly string Objective,Spotlight,GhostPreview,WorkedExample,ErrorPrevention,WhyLink,Celebration;public readonly bool Skippable,Replayable;
        public ArenaTutorialDescriptor(ArenaTutorialLesson lesson,string objective,string spotlight,string ghost,string example,string prevention,string why,string celebration){Lesson=lesson;Objective=objective;Spotlight=spotlight;GhostPreview=ghost;WorkedExample=example;ErrorPrevention=prevention;WhyLink=why;Celebration=celebration;Skippable=true;Replayable=true;}
    }
    public static class ArenaTutorialJourney
    {
        public static ArenaTutorialDescriptor Describe(ArenaTutorialLesson lesson)=>lesson switch
        {
            ArenaTutorialLesson.Movement=>new(lesson,"Move into Artifact control","selected Avatar + reachable space","safe path + endpoint","rotate without abandoning Forge","block illegal endpoint before lock","Why: movement stop","first clean rotation"),
            ArenaTutorialLesson.Skill=>new(lesson,"Use a predictive Skill","target shape + timing","enemy path hypothesis","aim where the target will be","show friendly-fire/line-of-sight risk","Why: hit or miss","signature Skill moment"),
            ArenaTutorialLesson.FleetCommand=>new(lesson,"Command the Stem Wing","sponsor + formation","accepted pose","Screen before hostile impact","preview Bandwidth cost/failure","Why: ship priority","Wing acknowledgement"),
            ArenaTutorialLesson.Scoring=>new(lesson,"Win two Fronts","live contribution tracks","next-score forecast","rotate after securing Archive","warn against unneeded dogpile","Why: Front score","visible Orbit win"),
            ArenaTutorialLesson.ResourceFailure=>new(lesson,"Recover from one resource failure","C/S/E/B failure lane","legal degraded behavior","Bandwidth loss keeps local autonomy","state exactly what will suspend","Why: failed command","successful repair/route"),
            ArenaTutorialLesson.Withdrawal=>new(lesson,"Preserve the next Orbit","Withdraw control + consequences","recall routes","concede now to keep Protocols","confirm Orbit concession","Why: preserved resources","safe fleet return"),
            _=>throw new ArgumentOutOfRangeException(nameof(lesson),lesson,null)
        };
    }
}
