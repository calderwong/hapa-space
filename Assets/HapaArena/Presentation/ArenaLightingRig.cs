using System;
using UnityEngine;

namespace Hapa.Arena.Presentation
{
    public enum ArenaLightingQuality { Low, Medium, High }

    [DisallowMultipleComponent]
    public sealed class ArenaLightingRig : MonoBehaviour
    {
        [SerializeField] private Light key;
        [SerializeField] private Light teamARim;
        [SerializeField] private Light teamBRim;
        [SerializeField] private Light artifactFill;
        [SerializeField] private ArenaLightingQuality quality=ArenaLightingQuality.High;

        public ArenaLightingQuality Quality=>quality;

        public void Configure(Light keyLight,Light rimA,Light rimB,Light artifact)
        {key=keyLight;teamARim=rimA;teamBRim=rimB;artifactFill=artifact;Validate();Apply(ArenaLightingQuality.High);}

        public void Validate()
        {if(key==null||teamARim==null||teamBRim==null||artifactFill==null)throw new InvalidOperationException("Arena lighting requires key, two team rims, and Artifact fill.");}

        public void Apply(ArenaLightingQuality value)
        {
            Validate();quality=value;var profile=Profile(value);
            key.intensity=profile.x;key.shadows=value==ArenaLightingQuality.High?LightShadows.Soft:value==ArenaLightingQuality.Medium?LightShadows.Hard:LightShadows.None;
            teamARim.intensity=profile.y;teamBRim.intensity=profile.y;artifactFill.intensity=profile.z;
            teamARim.enabled=profile.y>0f;teamBRim.enabled=profile.y>0f;artifactFill.enabled=profile.z>0f;
        }

        /// <summary>x=key, y=team rims, z=Artifact fill, w=shadow distance recommendation.</summary>
        public static Vector4 Profile(ArenaLightingQuality value) => value switch
        {
            ArenaLightingQuality.Low => new Vector4(1.65f,0f,0f,18f),
            ArenaLightingQuality.Medium => new Vector4(1.85f,2.8f,2.1f,28f),
            _ => new Vector4(2.05f,5.5f,4.5f,40f)
        };
    }
}
