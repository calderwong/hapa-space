using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Hapa.Arena.Presentation
{
    public enum ArenaWorldStatusKind { Identity, Selected, Targeted, Threatened, ResourceStarved, SponsorLinked, Disabled, Recalling, ObjectiveControl, Inspectable }
    public enum ArenaWorldStatusDensity { Overview, Focus, Maximum }

    [DisallowMultipleComponent]
    public sealed class ArenaWorldStatusPresenter : MonoBehaviour
    {
        [SerializeField] private string sourceCardId;[SerializeField] private string teamId;[SerializeField] private Camera arenaCamera;[SerializeField] private TextMesh label;[SerializeField] private ArenaWorldStatusDensity density;
        private HashSet<ArenaWorldStatusKind> active;
        public string VisibleLabel=>label==null?string.Empty:label.text;public ArenaWorldStatusDensity Density=>density;
        public void Configure(string cardId,string team,Camera camera,Transform anchor){sourceCardId=cardId;teamId=team;arenaCamera=camera;active??=new HashSet<ArenaWorldStatusKind>();var go=new GameObject("WorldStatusLabel");go.transform.SetParent(anchor,false);go.transform.localPosition=new Vector3(0,.35f,0);label=go.AddComponent<TextMesh>();label.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");label.fontSize=42;label.characterSize=.08f;label.anchor=TextAnchor.LowerCenter;label.alignment=TextAlignment.Center;label.color=ArenaVisualTheme.Team(team);active.Add(ArenaWorldStatusKind.Identity);SetDensity(ArenaWorldStatusDensity.Overview);Validate();}
        public void Validate(){if(string.IsNullOrWhiteSpace(sourceCardId)||string.IsNullOrWhiteSpace(teamId)||arenaCamera==null||label==null)throw new InvalidOperationException("World status presenter contract is incomplete.");}
        public void SetStatus(ArenaWorldStatusKind kind,bool enabled){active??=new HashSet<ArenaWorldStatusKind>();if(enabled)active.Add(kind);else active.Remove(kind);Refresh();}
        public void SetDensity(ArenaWorldStatusDensity value){density=value;Refresh();}
        public static string Compose(string sourceId,IEnumerable<ArenaWorldStatusKind> statuses,ArenaWorldStatusDensity density){var ordered=statuses.Distinct().OrderByDescending(Priority).ToList();var visible=density==ArenaWorldStatusDensity.Focus?ordered:ordered.Where(IsCritical).Take(density==ArenaWorldStatusDensity.Maximum?2:3).ToList();if(density==ArenaWorldStatusDensity.Focus&&visible.All(value=>value!=ArenaWorldStatusKind.Identity))visible.Insert(0,ArenaWorldStatusKind.Identity);var tokens=visible.Select(value=>Token(value,sourceId)).ToList();var hidden=ordered.Count-visible.Count;if(hidden>0&&visible.Count>0)tokens.Add($"+{hidden}");return string.Join("  ",tokens);}
        private void Refresh(){if(label!=null)label.text=Compose(sourceCardId,active,density);}
        private void LateUpdate(){if(label!=null&&arenaCamera!=null)label.transform.rotation=Quaternion.LookRotation(label.transform.position-arenaCamera.transform.position,Vector3.up);}
        private static bool IsCritical(ArenaWorldStatusKind value)=>value is ArenaWorldStatusKind.Selected or ArenaWorldStatusKind.Targeted or ArenaWorldStatusKind.Threatened or ArenaWorldStatusKind.ResourceStarved or ArenaWorldStatusKind.Disabled or ArenaWorldStatusKind.Recalling;
        private static int Priority(ArenaWorldStatusKind value)=>value switch{ArenaWorldStatusKind.Disabled=>100,ArenaWorldStatusKind.Recalling=>95,ArenaWorldStatusKind.Targeted=>90,ArenaWorldStatusKind.Threatened=>85,ArenaWorldStatusKind.ResourceStarved=>80,ArenaWorldStatusKind.Selected=>75,ArenaWorldStatusKind.ObjectiveControl=>60,ArenaWorldStatusKind.SponsorLinked=>50,ArenaWorldStatusKind.Inspectable=>40,_=>10};
        private static string Token(ArenaWorldStatusKind value,string source)=>value switch{ArenaWorldStatusKind.Identity=>source,ArenaWorldStatusKind.Selected=>"◆ SELECTED",ArenaWorldStatusKind.Targeted=>"◎ TARGETED",ArenaWorldStatusKind.Threatened=>"! THREAT",ArenaWorldStatusKind.ResourceStarved=>"R! STARVED",ArenaWorldStatusKind.SponsorLinked=>"↔ SPONSOR",ArenaWorldStatusKind.Disabled=>"× DISABLED",ArenaWorldStatusKind.Recalling=>"↩ RECALL",ArenaWorldStatusKind.ObjectiveControl=>"◇ CONTROL",_=>"i INSPECT"};
    }
}
