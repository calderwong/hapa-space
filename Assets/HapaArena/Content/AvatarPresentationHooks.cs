using UnityEngine;

namespace Hapa.Arena.Content
{
    /// <summary>Stable presentation hooks; no method is allowed to decide simulation truth.</summary>
    public sealed class AvatarPresentationHooks : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private Transform skillVfxOrigin;
        [SerializeField] private Transform scaleReference;
        [SerializeField] private AudioSource voiceSource;
        [SerializeField] private bool reducedMotion;

        public Animator Animator => animator;
        public Transform SkillVfxOrigin => skillVfxOrigin;
        public Transform ScaleReference => scaleReference;
        public AudioSource VoiceSource => voiceSource;
        public bool ReducedMotion => reducedMotion;

        public void Configure(Animator value, Transform vfxOrigin, Transform scaleMarker, AudioSource audioSource)
        {
            animator = value;
            skillVfxOrigin = vfxOrigin;
            scaleReference = scaleMarker;
            voiceSource = audioSource;
        }

        public void SetReducedMotion(bool enabled)
        {
            reducedMotion = enabled;
            if (animator != null) animator.speed = enabled ? 0f : 1f;
        }

        public void PlayIdle() => Play("ArenaIdle", 0.15f);
        public void PlayMove() => Play("ArenaMove", 0.1f);
        public void PlayBasicAttack() => Play("ArenaBasicAttack", 0.05f);
        public void PlaySkill() => Play("ArenaSkill", 0.05f);
        public void PlayDisableReturn() => Play("ArenaDisableReturn", 0.05f);

        private void Play(string state, float transitionSeconds)
        {
            if (animator == null || reducedMotion) return;
            animator.CrossFadeInFixedTime(state, transitionSeconds, 0, 0f);
        }
    }
}
