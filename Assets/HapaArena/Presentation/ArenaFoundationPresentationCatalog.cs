using System;
using System.Collections.Generic;
using System.Linq;

namespace Hapa.Arena.Presentation
{
    public readonly struct ArenaAvatarPresentationRecord
    {
        public readonly string Id,SourceCardId,Role,Silhouette,SignatureMoment,AssetState;
        public ArenaAvatarPresentationRecord(string id,string source,string role,string silhouette,string moment,string assetState){Id=id;SourceCardId=source;Role=role;Silhouette=silhouette;SignatureMoment=moment;AssetState=assetState;}
    }
    public readonly struct ArenaShipPresentationRecord
    {
        public readonly string Id,SourceCardId,Class,Silhouette,Lineage,LearningHook; public readonly int Compute,Storage,Energy,Bandwidth;
        public ArenaShipPresentationRecord(string id,string source,string kind,string silhouette,string lineage,string hook,int c,int s,int e,int b){Id=id;SourceCardId=source;Class=kind;Silhouette=silhouette;Lineage=lineage;LearningHook=hook;Compute=c;Storage=s;Energy=e;Bandwidth=b;}
    }

    /// <summary>Foundation presentation registry. Values are Arena projections; source Cards remain read-only.</summary>
    public static class ArenaFoundationPresentationCatalog
    {
        private static readonly string[] AvatarNames={"Red","Blue","Green","Falka","Thor","Thorson","Aruelia","Umi","Wulan","Bella","Bo","Domina","Chessy","Lumi","M.O.T.H.E.R"};
        private static readonly string[] Roles={"Vanguard","Controller","Support","Carry","Roamer"};
        private static readonly string[] Moments={"Fault Mark","Route Home","Repair Owner","Vector Bloom","Fuzz Break","Storm Relay","Trellis Bloom","Tide Memory","Ward Step","Prism Guard","Forge Drive","Crown Lock","Pattern Fork","Lumen Wake","Archive Return"};
        private static readonly string[] Nodes={"anvil","telemetry","worldbuilding-wiki","mlx-station","chat-app","crypto-node","lore-node","cymatica","consul-node-proto","agent-registry-node","spec-scaffold","wiki-viewer","trellis","media-hub","overwatch","maintenance-console","opportunity-node","quest-keeper","music-viz","graphify","lito","llada-node","luminastem-station","mesh2motion","omnivoice","keys-node","lance-node","open-tasks-node","media-node","janus-world-node"};
        public static IReadOnlyList<ArenaAvatarPresentationRecord> Avatars { get; }=AvatarNames.Select((name,i)=>new ArenaAvatarPresentationRecord("avatar:"+name.ToLowerInvariant().Replace(".",string.Empty),i<5?"foundation-avatar-"+(i+1):"avatar-dashboard:"+name.ToLowerInvariant(),Roles[i%5],$"{Roles[i%5].ToLowerInvariant()}-{i/5+1}-{(char)('a'+i)}",Moments[i],i==0?"canonical-rig":i<5?"approved-pilot-proxy":"approved-same-identity-fallback")).ToArray();
        public static IReadOnlyList<ArenaShipPresentationRecord> Ships { get; }=Nodes.Select((node,i)=>new ArenaShipPresentationRecord("ship:"+node,"hapa-ship-card-"+node,i%3==0?"Escort":i%3==1?"Specialist":"Capital",$"{(i%10)+1:00}-{(i%3==0?"dart":i%3==1?"ring":"ark")}",node,$"{node} demonstrates an inspectable Hapa capability and recovery path.",1+i%3,1+(i+1)%4,1+(i+2)%3,i%4)).ToArray();
        public static bool IsValid(out string reason)
        {
            if(Avatars.Count!=15||Ships.Count!=30){reason="Foundation counts diverge.";return false;}
            if(Avatars.Select(x=>x.Silhouette).Distinct().Count()!=15){reason="Avatar silhouettes collide.";return false;}
            if(Ships.Select(x=>x.Silhouette).Distinct().Count()<10){reason="Ship silhouettes lack breadth.";return false;}
            if(Avatars.Any(x=>string.IsNullOrWhiteSpace(x.SourceCardId)||string.IsNullOrWhiteSpace(x.SignatureMoment))||Ships.Any(x=>string.IsNullOrWhiteSpace(x.SourceCardId)||string.IsNullOrWhiteSpace(x.LearningHook))){reason="Source or identity data missing.";return false;}
            reason="PASS";return true;
        }
    }
}
