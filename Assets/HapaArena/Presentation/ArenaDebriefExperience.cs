using System;

namespace Hapa.Arena.Presentation
{
    public readonly struct ArenaDebriefItem
    {
        public readonly string Category,Claim,ReplayEvidence,LearningHook;
        public ArenaDebriefItem(string category,string claim,string evidence,string hook){Category=category;Claim=claim;ReplayEvidence=evidence;LearningHook=hook;}
    }
    public readonly struct ArenaDebriefSummary
    {
        public readonly string StrategicLesson,EpisodeCardId,EpisodeStatus,Provenance,NextExperiment;public readonly int QuickRematchInteractions;public readonly ArenaDebriefItem[] Items;
        public ArenaDebriefSummary(string lesson,string id,string status,string provenance,string next,int rematch,ArenaDebriefItem[] items){StrategicLesson=lesson;EpisodeCardId=id;EpisodeStatus=status;Provenance=provenance;NextExperiment=next;QuickRematchInteractions=rematch;Items=items;}
    }
    public static class ArenaDebriefExperience
    {
        public static ArenaDebriefSummary FoundationFixture()=>new(
            "We retained targeting data but lost Bandwidth for the rotation; local autonomy held while remote commands failed.",
            "arena-episode:foundation-fixture:42","GENERATED — REVIEW REQUIRED","ruleset foundation-1 · content bundle pinned · seed 42 · authoritative replay hash",
            "Try Signal Mesh one Pulse earlier, then compare Artifact score and Bandwidth saturation.",2,
            new[]{
                new ArenaDebriefItem("Turning Point","Artifact swung after the Bandwidth constraint.","replay:pulse-3:event-12","Observe command capacity before rotating."),
                new ArenaDebriefItem("Front Swing","Forge held while Artifact changed control.","replay:pulse-3:front-delta","Pressure in one Front can fund a safe concession elsewhere."),
                new ArenaDebriefItem("Resource Failure","Remote commands failed; local Ship autonomy continued.","replay:pulse-3:resource-bandwidth","Bandwidth coordinates; it is not Energy."),
                new ArenaDebriefItem("Formation","Signal Mesh improved scan/relay but increased Bandwidth demand.","replay:pulse-2:formation-signal-mesh","Formation changes behavior and cost."),
                new ArenaDebriefItem("Sponsor","Telemetry Picket returned through an attributed recall route.","replay:pulse-4:sponsor-return","Disable is recoverable manifestation state."),
                new ArenaDebriefItem("Return Lesson","Preserve the route home before the rotation.","replay:why:artifact","Recovery keeps history and responsibility visible.")
            });
    }
}
