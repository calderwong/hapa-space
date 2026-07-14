using System;
using System.Collections.Generic;
using UnityEngine;

namespace Hapa.Arena.Presentation
{
    public enum ArenaTelegraphKind
    {
        MovementPreview,
        CommittedPath,
        HostilePrediction,
        ConfirmedAttack,
        AreaDanger,
        Intercept,
        Collision,
        ResourceFailure,
        TargetLock,
        ResolvedConsequence
    }

    public enum ArenaLinePattern { Dotted, Segmented, Dashed, Solid, Double, Broken, PulseBoundary, Bracket }

    public readonly struct ArenaTelegraphDescriptor
    {
        public ArenaTelegraphDescriptor(ArenaTelegraphKind kind,ArenaLinePattern pattern,string glyph,int layer,float startWidth,float endWidth,float lifetimeSeconds,bool critical,bool animated)
        {
            Kind=kind;Pattern=pattern;Glyph=glyph;Layer=layer;StartWidth=startWidth;EndWidth=endWidth;LifetimeSeconds=lifetimeSeconds;Critical=critical;Animated=animated;
        }
        public ArenaTelegraphKind Kind{get;}
        public ArenaLinePattern Pattern{get;}
        public string Glyph{get;}
        public int Layer{get;}
        public float StartWidth{get;}
        public float EndWidth{get;}
        public float LifetimeSeconds{get;}
        public bool Critical{get;}
        public bool Animated{get;}
    }

    /// <summary>Deterministic presentation mapping from authoritative/public state to readable geometry.</summary>
    public static class ArenaTelegraphLanguage
    {
        private static readonly Dictionary<string,Material> Materials=new Dictionary<string,Material>();
        private static readonly Dictionary<ArenaLinePattern,Texture2D> Patterns=new Dictionary<ArenaLinePattern,Texture2D>();

        public static ArenaTelegraphDescriptor Describe(ArenaTelegraphKind kind) => kind switch
        {
            ArenaTelegraphKind.MovementPreview => new(kind,ArenaLinePattern.Dotted,"···",5,.095f,.025f,0f,false,false),
            ArenaTelegraphKind.CommittedPath => new(kind,ArenaLinePattern.Solid,"LOCK",5,.14f,.04f,0f,true,false),
            ArenaTelegraphKind.HostilePrediction => new(kind,ArenaLinePattern.Dashed,"?",5,.12f,.025f,0f,false,false),
            ArenaTelegraphKind.ConfirmedAttack => new(kind,ArenaLinePattern.Solid,"HIT",6,.18f,.055f,.42f,true,true),
            ArenaTelegraphKind.AreaDanger => new(kind,ArenaLinePattern.PulseBoundary,"!!",5,.18f,.18f,0f,true,true),
            ArenaTelegraphKind.Intercept => new(kind,ArenaLinePattern.Bracket,"I",6,.2f,.05f,.32f,true,true),
            ArenaTelegraphKind.Collision => new(kind,ArenaLinePattern.Double,"×",6,.22f,.08f,.42f,true,false),
            ArenaTelegraphKind.ResourceFailure => new(kind,ArenaLinePattern.Broken,"R!",6,.16f,.04f,.7f,true,false),
            ArenaTelegraphKind.TargetLock => new(kind,ArenaLinePattern.Bracket,"LOCK",5,.16f,.05f,0f,true,false),
            _ => new(kind,ArenaLinePattern.Segmented,"✓",6,.2f,.02f,.55f,true,true)
        };

        public static Color ColorFor(ArenaTelegraphKind kind,string teamId,ArenaPaletteMode mode=ArenaPaletteMode.Standard) => kind switch
        {
            ArenaTelegraphKind.AreaDanger => ArenaVisualTheme.Danger,
            ArenaTelegraphKind.Collision => ArenaVisualTheme.Warning,
            ArenaTelegraphKind.ResourceFailure => ArenaVisualTheme.Warning,
            ArenaTelegraphKind.ResolvedConsequence => ArenaVisualTheme.Confirmed,
            ArenaTelegraphKind.Intercept => ArenaVisualTheme.Archive,
            _ => ArenaVisualTheme.Team(teamId,mode)
        };

        public static ArenaTelegraphDescriptor ConfigureLine(LineRenderer line,ArenaTelegraphKind kind,string teamId,ArenaPaletteMode mode=ArenaPaletteMode.Standard,bool reducedEffects=false)
        {
            if(line==null)throw new ArgumentNullException(nameof(line));
            var descriptor=Describe(kind);
            line.startWidth=descriptor.StartWidth;
            line.endWidth=descriptor.EndWidth;
            line.numCapVertices=descriptor.Pattern==ArenaLinePattern.Solid?4:0;
            line.numCornerVertices=3;
            line.textureMode=LineTextureMode.Tile;
            line.sharedMaterial=MaterialFor(kind,teamId,mode,descriptor.Pattern);
            line.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            line.receiveShadows=false;
            line.alignment=LineAlignment.View;
            if(reducedEffects) line.widthMultiplier=.9f;
            return descriptor;
        }

        private static Material MaterialFor(ArenaTelegraphKind kind,string teamId,ArenaPaletteMode mode,ArenaLinePattern pattern)
        {
            var key=$"{kind}:{teamId}:{mode}";
            if(Materials.TryGetValue(key,out var cached))return cached;
            var shader=Shader.Find("Sprites/Default")??Shader.Find("Universal Render Pipeline/Unlit")??Shader.Find("Unlit/Texture");
            var material=new Material(shader){name=$"Telegraph_{key}"};
            var color=ColorFor(kind,teamId,mode);
            ArenaVisualTheme.SetColor(material,color);
            var texture=Pattern(pattern);
            if(material.HasProperty("_BaseMap"))material.SetTexture("_BaseMap",texture);
            if(material.HasProperty("_MainTex"))material.SetTexture("_MainTex",texture);
            Materials[key]=material;
            return material;
        }

        private static Texture2D Pattern(ArenaLinePattern pattern)
        {
            if(Patterns.TryGetValue(pattern,out var cached))return cached;
            const int width=16;var texture=new Texture2D(width,1,TextureFormat.RGBA32,false){name=$"TelegraphPattern_{pattern}",wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Point};
            for(var x=0;x<width;x++)texture.SetPixel(x,0,Visible(pattern,x,width)?ArenaVisualTheme.White:Color.clear);
            texture.Apply(false,true);Patterns[pattern]=texture;return texture;
        }

        private static bool Visible(ArenaLinePattern pattern,int x,int width) => pattern switch
        {
            ArenaLinePattern.Dotted => x%4==0,
            ArenaLinePattern.Segmented => x%6<3,
            ArenaLinePattern.Dashed => x%8<5,
            ArenaLinePattern.Broken => x%8<2||x%8>5,
            ArenaLinePattern.Double => x<3||x>=width-3,
            ArenaLinePattern.PulseBoundary => x%4<2,
            ArenaLinePattern.Bracket => x<4||x>=width-4,
            _ => true
        };
    }
}
