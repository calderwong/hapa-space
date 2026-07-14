using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Hapa.Arena.Presentation
{
    public enum ArenaPostProcessQuality { Low, Medium, High }

    [DisallowMultipleComponent]
    public sealed class ArenaPostProcessRig : MonoBehaviour
    {
        [SerializeField] private Camera arenaCamera;[SerializeField] private Volume volume;[SerializeField] private ArenaPostProcessQuality quality=ArenaPostProcessQuality.High;[SerializeField] private bool reducedEffects;
        public ArenaPostProcessQuality Quality=>quality;public bool ReducedEffects=>reducedEffects;public bool UsesDepthOfField=>false;
        public void Configure(Camera camera){arenaCamera=camera;ValidateCamera();EnsureVolume();arenaCamera.GetUniversalAdditionalCameraData().renderPostProcessing=true;Apply(ArenaPostProcessQuality.High);}
        private void Awake(){if(arenaCamera!=null){EnsureVolume();arenaCamera.GetUniversalAdditionalCameraData().renderPostProcessing=true;Apply(quality);}}
        public void SetReducedEffects(bool value){reducedEffects=value;Apply(value?ArenaPostProcessQuality.Low:quality);}
        public void Apply(ArenaPostProcessQuality value)
        {
            ValidateCamera();EnsureVolume();quality=value;var settings=Settings(value);
            var profile=volume.profile;var bloom=GetOrAdd<Bloom>(profile);bloom.active=settings.x>0f;bloom.intensity.Override(settings.x);bloom.threshold.Override(settings.y);bloom.scatter.Override(.58f);
            var tone=GetOrAdd<Tonemapping>(profile);tone.active=true;tone.mode.Override(value==ArenaPostProcessQuality.High?TonemappingMode.ACES:TonemappingMode.Neutral);
            var color=GetOrAdd<ColorAdjustments>(profile);color.active=true;color.contrast.Override(settings.z);color.saturation.Override(value==ArenaPostProcessQuality.High?-3f:0f);color.postExposure.Override(value==ArenaPostProcessQuality.High?.2f:value==ArenaPostProcessQuality.Medium?.1f:0f);
            var vignette=GetOrAdd<Vignette>(profile);vignette.active=settings.w>0f;vignette.intensity.Override(settings.w);vignette.smoothness.Override(.42f);
        }
        public static Vector4 Settings(ArenaPostProcessQuality value)=>value switch{ArenaPostProcessQuality.Low=>new Vector4(0f,2f,0f,0f),ArenaPostProcessQuality.Medium=>new Vector4(.12f,1.3f,4f,.07f),_=>new Vector4(.22f,1.15f,6f,.11f)};
        private void ValidateCamera(){if(arenaCamera==null)throw new InvalidOperationException("Arena post-processing requires a Camera.");}
        private void EnsureVolume(){if(volume==null){var go=new GameObject("ArenaGlobalVolume");go.transform.SetParent(transform,false);volume=go.AddComponent<Volume>();volume.isGlobal=true;volume.priority=10f;}if(volume.sharedProfile==null)volume.profile=ScriptableObject.CreateInstance<VolumeProfile>();}
        private static T GetOrAdd<T>(VolumeProfile profile)where T:VolumeComponent{if(profile.TryGet<T>(out var value))return value;return profile.Add<T>(true);}
    }
}
