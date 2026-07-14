using UnityEngine;
using System.Collections.Generic;

namespace Hapa.Arena.Presentation
{
    public enum ArenaPaletteMode { Standard, HighContrast, ColorVisionSafe }
    public enum ArenaResourceKind { Compute, Storage, Energy, Bandwidth }
    public enum ArenaStateKind { Idle, Preview, PublicIntent, Locked, Confirmed, Warning, Danger, Disabled }
    public enum ArenaRecordKind { Protocol, Skill, Avatar, Node, Media, Resource, Quest, Danger, Lore }
    public enum ArenaMaterialRole { Environment, Avatar, Ship, Objective, Telegraph, Hologram, Preview, Danger }

    /// <summary>
    /// Canonical semantic presentation tokens for the Foundation Arena.
    /// Contract: Assets/HapaArena/Docs/Contracts/foundation-aa-visual-motion-contract-v1.md
    /// </summary>
    public static class ArenaVisualTheme
    {
        private static readonly Dictionary<string,Material> MaterialCache=new Dictionary<string,Material>();
        public static readonly Color Void = new Color(0.006f, 0.012f, 0.03f, 1f);
        public static readonly Color Panel = new Color(0.018f, 0.045f, 0.085f, 0.94f);
        public static readonly Color PanelRaised = new Color(0.035f, 0.085f, 0.14f, 0.96f);
        public static readonly Color TextPrimary = new Color(0.93f, 0.97f, 1f, 1f);
        public static readonly Color TextSecondary = new Color(0.55f, 0.68f, 0.78f, 1f);
        public static readonly Color TeamA = new Color(0.02f, 0.82f, 1f, 1f);
        public static readonly Color TeamB = new Color(1f, 0.16f, 0.43f, 1f);
        public static readonly Color ShipA = new Color(0.19f, 1f, 0.72f, 1f);
        public static readonly Color ShipB = new Color(1f, 0.63f, 0.14f, 1f);
        public static readonly Color Forge = new Color(1f, 0.34f, 0.12f, 1f);
        public static readonly Color Artifact = new Color(0.73f, 0.38f, 1f, 1f);
        public static readonly Color Archive = new Color(0.06f, 0.84f, 0.94f, 1f);
        public static readonly Color Confirmed = new Color(0.24f, 1f, 0.62f, 1f);
        public static readonly Color Warning = new Color(1f, 0.76f, 0.15f, 1f);
        public static readonly Color Danger = new Color(1f, 0.16f, 0.32f, 1f);
        public static readonly Color Black = new Color(0f,0f,0f,1f);
        public static readonly Color White = new Color(1f,1f,1f,1f);
        public static readonly Color Disabled = new Color(.31f,.36f,.43f,1f);
        public static readonly Color Deck = new Color(.012f,.028f,.055f,1f);
        public static readonly Color Lane = new Color(.018f,.05f,.09f,1f);
        public static readonly Color Structure = new Color(.04f,.07f,.11f,1f);
        public static readonly Color ObjectiveBase = new Color(.055f,.09f,.14f,1f);
        public static readonly Color Edge = new Color(.04f,.22f,.34f,1f);
        public static readonly Color KeyLight = new Color(.72f,.84f,1f,1f);
        public static readonly Color HighContrastTeamA = new Color(.1f,.75f,1f,1f);
        public static readonly Color HighContrastTeamB = new Color(1f,.82f,.1f,1f);
        public static readonly Color ColorVisionTeamA = new Color(.1f,.52f,1f,1f);
        public static readonly Color ColorVisionTeamB = new Color(1f,.62f,.08f,1f);
        public static readonly Color GrayscaleTeamA = new Color(.9f,.9f,.9f,1f);
        public static readonly Color GrayscaleTeamB = new Color(.32f,.32f,.32f,1f);
        public static readonly Color GrayscaleShipA = new Color(.72f,.72f,.72f,1f);
        public static readonly Color GrayscaleShipB = new Color(.48f,.48f,.48f,1f);
        public static readonly Color GrayscalePreviewB = new Color(.42f,.42f,.42f,1f);
        public static readonly Color Compute = new Color(.31f,.67f,1f,1f);
        public static readonly Color Storage = new Color(.62f,.45f,1f,1f);
        public static readonly Color Energy = new Color(1f,.76f,.15f,1f);
        public static readonly Color Bandwidth = new Color(.05f,.95f,.98f,1f);

        public static Color Front(string id) => id == "forge" ? Forge : id == "archive" ? Archive : Artifact;

        public static Color Team(string teamId,ArenaPaletteMode mode=ArenaPaletteMode.Standard)
        {
            var isA=teamId=="A";
            return mode switch
            {
                ArenaPaletteMode.HighContrast => isA?HighContrastTeamA:HighContrastTeamB,
                ArenaPaletteMode.ColorVisionSafe => isA?ColorVisionTeamA:ColorVisionTeamB,
                _ => isA?TeamA:TeamB
            };
        }

        public static Color Ship(string teamId,ArenaPaletteMode mode=ArenaPaletteMode.Standard)
            => mode==ArenaPaletteMode.Standard?(teamId=="A"?ShipA:ShipB):Team(teamId,mode);

        public static Color Resource(ArenaResourceKind kind) => kind switch
        {
            ArenaResourceKind.Compute => Compute,
            ArenaResourceKind.Storage => Storage,
            ArenaResourceKind.Energy => Energy,
            _ => Bandwidth
        };

        public static Color State(ArenaStateKind state) => state switch
        {
            ArenaStateKind.Preview => Archive,
            ArenaStateKind.PublicIntent => Artifact,
            ArenaStateKind.Locked => Warning,
            ArenaStateKind.Confirmed => Confirmed,
            ArenaStateKind.Warning => Warning,
            ArenaStateKind.Danger => Danger,
            ArenaStateKind.Disabled => Disabled,
            _ => TextSecondary
        };

        public static Color Record(ArenaRecordKind kind) => kind switch
        {
            ArenaRecordKind.Protocol => Archive,
            ArenaRecordKind.Skill => Confirmed,
            ArenaRecordKind.Avatar => Artifact,
            ArenaRecordKind.Node => Compute,
            ArenaRecordKind.Media => Artifact,
            ArenaRecordKind.Resource => Warning,
            ArenaRecordKind.Quest => Warning,
            ArenaRecordKind.Danger => Danger,
            _ => new Color(1f,.43f,.6f,1f)
        };

        public static string StateGlyph(ArenaStateKind state) => state switch
        {
            ArenaStateKind.Preview => "···",
            ArenaStateKind.PublicIntent => "///",
            ArenaStateKind.Locked => "LOCK",
            ArenaStateKind.Confirmed => "✓",
            ArenaStateKind.Warning => "!",
            ArenaStateKind.Danger => "!!",
            ArenaStateKind.Disabled => "×",
            _ => "•"
        };

        public static Color WithAlpha(Color color,float alpha) => new Color(color.r,color.g,color.b,alpha);
        public static Color PanelAt(float alpha) => WithAlpha(Panel,alpha);

        public static Material Lit(Color color, float metallic = 0.15f, float smoothness = 0.62f)
        {
            var key=$"lit:{ColorUtility.ToHtmlStringRGBA(color)}:{metallic:F3}:{smoothness:F3}";
            if(MaterialCache.TryGetValue(key,out var cached)&&cached!=null)return cached;
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var material = new Material(shader) { color = color, name=key };
            SetColor(material, color);
            if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
            MaterialCache[key]=material;
            return material;
        }

        public static Material Emissive(Color color, float intensity = 2f)
        {
            var key=$"emissive:{ColorUtility.ToHtmlStringRGBA(color)}:{intensity:F3}";
            if(MaterialCache.TryGetValue(key,out var cached)&&cached!=null)return cached;
            var shader=Shader.Find("Universal Render Pipeline/Lit")??Shader.Find("Standard");
            var material=new Material(shader){color=color,name=key};SetColor(material,color);
            if(material.HasProperty("_Metallic"))material.SetFloat("_Metallic",.05f);
            if(material.HasProperty("_Smoothness"))material.SetFloat("_Smoothness",.82f);
            if (material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", color * intensity);
            }
            MaterialCache[key]=material;
            return material;
        }

        public static float MaximumEmission(ArenaMaterialRole role) => role switch
        {
            ArenaMaterialRole.Environment => 1.4f,
            ArenaMaterialRole.Avatar => 2.2f,
            ArenaMaterialRole.Ship => 2.8f,
            ArenaMaterialRole.Objective => 2.4f,
            ArenaMaterialRole.Telegraph => 2f,
            ArenaMaterialRole.Danger => 3f,
            _ => 1.6f
        };

        public static int CachedMaterialCount=>MaterialCache.Count;

        public static void SetColor(Material material, Color color)
        {
            material.color = color;
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        }
    }
}
