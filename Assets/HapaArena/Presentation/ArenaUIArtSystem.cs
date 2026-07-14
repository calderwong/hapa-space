using UnityEngine;

namespace Hapa.Arena.Presentation
{
    public enum ArenaUISurface { Muster,Planning,Resources,Score,Cooldown,Why,Replay,Debrief,Tutorial,Settings,Tooltip,Comparison,Draft,CardInspection }
    public enum ArenaCanonBadge { HardCanon,SoftCanon,Scaffold,Generated,Perspective,Disputed,Deprecated }
    public readonly struct ArenaUIStyle
    {
        public readonly int Title,Body,Caption,Minimum;public readonly string Icon,LayoutRule;public readonly Color Accent;
        public ArenaUIStyle(int title,int body,int caption,int minimum,string icon,string layout,Color accent){Title=title;Body=body;Caption=caption;Minimum=minimum;Icon=icon;LayoutRule=layout;Accent=accent;}
    }
    public static class ArenaUIArtSystem
    {
        public const int MinimumBodyPixels=16;
        public static ArenaUIStyle Describe(ArenaUISurface surface)
        {
            var accent=surface switch{ArenaUISurface.Why=>ArenaVisualTheme.Artifact,ArenaUISurface.Muster=>ArenaVisualTheme.TeamA,ArenaUISurface.Debrief=>ArenaVisualTheme.Confirmed,ArenaUISurface.Tutorial=>ArenaVisualTheme.Archive,_=>ArenaVisualTheme.TextSecondary};
            return new ArenaUIStyle(28,18,14,MinimumBodyPixels,Icon(surface),"safe-area + responsive anchors + keyboard/controller/touch parity",accent);
        }
        public static string CanonLabel(ArenaCanonBadge badge)=>badge switch{ArenaCanonBadge.HardCanon=>"CANON",ArenaCanonBadge.SoftCanon=>"SOFT",ArenaCanonBadge.Scaffold=>"SCAFFOLD",ArenaCanonBadge.Generated=>"GENERATED",ArenaCanonBadge.Perspective=>"PERSPECTIVE",ArenaCanonBadge.Disputed=>"DISPUTED",ArenaCanonBadge.Deprecated=>"DEPRECATED",_=>"UNKNOWN"};
        private static string Icon(ArenaUISurface s)=>s switch{ArenaUISurface.Muster=>"CARDS",ArenaUISurface.Planning=>"PLAN",ArenaUISurface.Resources=>"C/S/E/B",ArenaUISurface.Score=>"2/3",ArenaUISurface.Cooldown=>"T",ArenaUISurface.Why=>"WHY",ArenaUISurface.Replay=>"▶",ArenaUISurface.Debrief=>"RETURN",ArenaUISurface.Tutorial=>"LEARN",ArenaUISurface.Settings=>"GEAR",ArenaUISurface.Tooltip=>"i",ArenaUISurface.Comparison=>"VS",ArenaUISurface.Draft=>"PICK",ArenaUISurface.CardInspection=>"SOURCE",_=>"UI"};
    }
}
