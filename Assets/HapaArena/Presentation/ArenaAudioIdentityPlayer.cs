using System;
using System.Collections.Generic;
using UnityEngine;

namespace Hapa.Arena.Presentation
{
    [DisallowMultipleComponent]
    public sealed class ArenaAudioIdentityPlayer : MonoBehaviour
    {
        [SerializeField] private ArenaAudioIdentityCatalog catalog;
        [SerializeField] private bool muted;
        private readonly Dictionary<string,AudioSource> sources=new Dictionary<string,AudioSource>();
        private readonly Dictionary<string,float> volumes=new Dictionary<string,float>{{"identity",.82f},{"ships",.78f},{"ambience",.34f},{"music",.68f},{"warnings",.72f}};
        private readonly Dictionary<string,float> lastPlay=new Dictionary<string,float>();
        public bool Muted=>muted;
        public void Configure(ArenaAudioIdentityCatalog value){catalog=value;}
        public void SetMuted(bool value){muted=value;foreach(var source in sources.Values)source.mute=value;}
        public void SetGroupVolume(string group,float value){volumes[group]=Mathf.Clamp01(value);if(sources.TryGetValue(group,out var source))source.volume=volumes[group];}
        public bool PlayCue(string id)
        {
            var entry=catalog?.Find(id);if(entry?.clip==null)return false;var now=Time.unscaledTime;if(lastPlay.TryGetValue(id,out var prior)&&now-prior<entry.cooldownSeconds)return false;lastPlay[id]=now;var source=Source(entry.group);source.mute=muted;source.volume=volumes.TryGetValue(entry.group,out var volume)?volume:1f;if(entry.loop){source.clip=entry.clip;source.loop=true;if(!source.isPlaying)source.Play();}else source.PlayOneShot(entry.clip);return true;
        }
        public void PauseAll(){foreach(var source in sources.Values)source.Pause();}
        public void ResumeAll(){foreach(var source in sources.Values)source.UnPause();}
        public void StopAll(){foreach(var source in sources.Values){source.Stop();source.clip=null;source.loop=false;}}
        private AudioSource Source(string group){if(sources.TryGetValue(group,out var source))return source;source=gameObject.AddComponent<AudioSource>();source.playOnAwake=false;sources[group]=source;return source;}
        private void OnDestroy(){StopAll();}
    }
}
