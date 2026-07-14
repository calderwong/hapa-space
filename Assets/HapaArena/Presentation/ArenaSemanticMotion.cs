using UnityEngine;

namespace Hapa.Arena.Presentation
{
    public enum ArenaMotionIntent
    {
        Select, Hover, Commit, Launch, Move, Turn, Attack, Hit, Shield, Interrupt,
        Disable, Recall, Repair, Score, ResourceGain, ResourceLoss, Inspect
    }

    public readonly struct ArenaMotionDescriptor
    {
        public readonly ArenaMotionIntent Intent;
        public readonly float Duration;
        public readonly bool Interruptible;
        public readonly string ReducedMotionBehavior;
        public readonly string CompletionState;
        public ArenaMotionDescriptor(ArenaMotionIntent intent,float duration,bool interruptible,string reduced,string completion)
        { Intent=intent;Duration=duration;Interruptible=interruptible;ReducedMotionBehavior=reduced;CompletionState=completion; }
    }

    /// <summary>Presentation-only motion. It never reads or mutates match authority.</summary>
    [DisallowMultipleComponent]
    public sealed class ArenaSemanticMotion : MonoBehaviour
    {
        [SerializeField] private Vector3 bob = new Vector3(0f, 0.08f, 0f);
        [SerializeField] private Vector3 rotationPerSecond = new Vector3(0f, 12f, 0f);
        [SerializeField] private float frequency = 0.65f;
        [SerializeField] private float phase;
        [SerializeField] private bool reducedMotion;
        private Vector3 origin;

        public bool ReducedMotion => reducedMotion;
        public ArenaMotionIntent ActiveIntent { get; private set; }
        public float ActiveDuration { get; private set; }

        public static ArenaMotionDescriptor Describe(ArenaMotionIntent intent)
        {
            switch(intent)
            {
                case ArenaMotionIntent.Hover:return new(intent,.12f,true,"outline","hovered");
                case ArenaMotionIntent.Select:return new(intent,.16f,true,"outline+glyph","selected");
                case ArenaMotionIntent.Commit:return new(intent,.18f,false,"lock-glyph","committed");
                case ArenaMotionIntent.Launch:return new(intent,.36f,true,"launch-line","active");
                case ArenaMotionIntent.Move:return new(intent,.32f,true,"path-step","positioned");
                case ArenaMotionIntent.Turn:return new(intent,.16f,true,"facing-glyph","facing");
                case ArenaMotionIntent.Attack:return new(intent,.28f,true,"target-flash","attacked");
                case ArenaMotionIntent.Hit:return new(intent,.14f,true,"impact-glyph","damaged");
                case ArenaMotionIntent.Shield:return new(intent,.22f,true,"shield-ring","shielded");
                case ArenaMotionIntent.Interrupt:return new(intent,.18f,false,"interrupt-glyph","interrupted");
                case ArenaMotionIntent.Disable:return new(intent,.42f,false,"disabled-glyph","disabled");
                case ArenaMotionIntent.Recall:return new(intent,.48f,true,"recall-line","recalled");
                case ArenaMotionIntent.Repair:return new(intent,.38f,true,"repair-glyph","repaired");
                case ArenaMotionIntent.Score:return new(intent,.34f,false,"score-delta","scored");
                case ArenaMotionIntent.ResourceGain:return new(intent,.24f,true,"plus-label","resource-updated");
                case ArenaMotionIntent.ResourceLoss:return new(intent,.24f,true,"minus-label","resource-updated");
                case ArenaMotionIntent.Inspect:return new(intent,.20f,true,"focus-outline","inspected");
                default:throw new System.ArgumentOutOfRangeException(nameof(intent),intent,null);
            }
        }

        public void Play(ArenaMotionIntent intent,bool skip=false)
        {
            var descriptor=Describe(intent);ActiveIntent=intent;ActiveDuration=descriptor.Duration;
            if(skip||reducedMotion){ApplyCompletion(intent);return;}
            // This component intentionally presents state only. Authority is already committed.
            var amplitude=(intent is ArenaMotionIntent.Hit or ArenaMotionIntent.Interrupt)?.08f:.035f;
            bob=new Vector3(0,amplitude,0);frequency=Mathf.Max(.25f,1f/descriptor.Duration);
        }

        private void ApplyCompletion(ArenaMotionIntent intent)
        {
            transform.localPosition=origin;
            if(intent==ArenaMotionIntent.Disable)transform.localScale=Vector3.one*.82f;
            else if(intent==ArenaMotionIntent.Select||intent==ArenaMotionIntent.Hover)transform.localScale=Vector3.one*1.04f;
            else transform.localScale=Vector3.one;
        }

        public void Configure(Vector3 bobAmount, Vector3 rotationSpeed, float cycles, float phaseOffset, bool reduce = false)
        {
            bob = bobAmount;
            rotationPerSecond = rotationSpeed;
            frequency = cycles;
            phase = phaseOffset;
            reducedMotion = reduce;
            origin = transform.localPosition;
        }

        public void SetReducedMotion(bool value)
        {
            reducedMotion = value;
            if (value) transform.localPosition = origin;
        }

        private void Awake() => origin = transform.localPosition;

        private void Update()
        {
            if (reducedMotion) return;
            transform.localPosition = origin + bob * Mathf.Sin((Time.unscaledTime + phase) * frequency * Mathf.PI * 2f);
            transform.Rotate(rotationPerSecond * Time.unscaledDeltaTime, Space.Self);
        }
    }
}
