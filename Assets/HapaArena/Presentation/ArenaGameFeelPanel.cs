using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Hapa.Arena.Presentation
{
    [DisallowMultipleComponent]
    public sealed class ArenaGameFeelPanel:MonoBehaviour
    {
        [SerializeField] private Text phaseText;
        [SerializeField] private Image phaseBar;
        [SerializeField] private Text accessibilityText;
        private Coroutine reveal;
        public string CurrentPhase{get;private set;}="IDLE";
        public bool ReducedMotion{get;private set;}
        public bool Muted{get;private set;}
        public bool IsSkippable=>reveal!=null;
        public void Configure(Text phase,Image bar,Text accessibility){phaseText=phase;phaseBar=bar;accessibilityText=accessibility;Validate();ShowLocalInput();}
        private void Update(){if(reveal!=null&&Keyboard.current?.enterKey.wasPressedThisFrame==true)SkipToRecovery();}
        public void Validate(){if(phaseText==null||phaseBar==null||accessibilityText==null)throw new InvalidOperationException("Game-feel panel references are incomplete.");}
        public void ShowLocalInput(){Set("LOCAL INPUT // SELECTED // PENDING AUTHORITY",.18f,ArenaVisualTheme.State(ArenaStateKind.Preview),"Immediate feedback does not claim legality or Lock.");}
        public void ShowAuthorityLock(){Set("AUTHORITY ACK // ORDER LOCKED // EXACT ORDER IMMUTABLE",.36f,ArenaVisualTheme.State(ArenaStateKind.Locked),"Server acknowledgement is visually distinct from local selection.");}
        public void ShowAnticipation(){Set("REVEAL // ANTICIPATION 220ms // TARGET + INTENT VISIBLE",.58f,ArenaVisualTheme.State(ArenaStateKind.PublicIntent),"ENTER skips to recovery; no event is skipped.");}
        public void ShowImpact(){Set("REVEAL // IMPACT 140ms // CONSEQUENCE + SCORE DELTA",.78f,ArenaVisualTheme.State(ArenaStateKind.Danger),"Audio ducks 9dB; impact is captioned and never the only signal.");}
        public void ShowRecovery(){Set("REVEAL // RECOVERY 240ms // WHY + NEXT LEGAL CHOICE",1f,ArenaVisualTheme.State(ArenaStateKind.Confirmed),"Authoritative result, score, and Why remain inspectable.");}
        public void ShowMaximumDensity(){Set("MAX DENSITY // 2 HIGH + 4 MEDIUM PER FRONT",.88f,ArenaVisualTheme.State(ArenaStateKind.Warning),"Overflow collapses to contour, icon, subtitle, event marker, and count.");}
        public void ShowVariantInstant(){Set("VARIANT A // INSTANT // 0ms ANTICIPATION // 220ms TOTAL",.34f,ArenaVisualTheme.Archive,"Fastest response; weak target/consequence anticipation.");}
        public void ShowVariantFoundation(){Set("VARIANT B // FOUNDATION // 220 + 140 + 240ms",.66f,ArenaVisualTheme.Artifact,"Bounded anticipation, impact, recovery, skip, and Why handoff.");}
        public void ShowVariantHeavy(){Set("VARIANT C // HEAVY // 700 + 280 + 520ms",1f,ArenaVisualTheme.Forge,"Highest drama; instrumented as avoidable waiting risk.");}
        public void SetAccessibilityMode(bool reducedMotion,bool muted){ReducedMotion=reducedMotion;Muted=muted;accessibilityText.text=$"REDUCED MOTION {(reducedMotion?"ON":"OFF")} // AUDIO {(muted?"MUTED":"ON")} // SUBTITLES ON";if(reducedMotion)Set("REDUCED MOTION // STATIC INTENT > 150ms STATE SWAP > RESULT",1f,Color.white,"No camera travel, shake, flicker, parallax, or persistent loop.");}
        public void PlayFoundationReveal(){if(reveal!=null)StopCoroutine(reveal);reveal=StartCoroutine(RevealRoutine());}
        public void SkipToRecovery(){if(reveal!=null){StopCoroutine(reveal);reveal=null;}ShowRecovery();}
        private IEnumerator RevealRoutine(){ShowAnticipation();yield return new WaitForSecondsRealtime(ReducedMotion ? .15f : .22f);ShowImpact();yield return new WaitForSecondsRealtime(ReducedMotion ? .15f : .14f);ShowRecovery();reveal=null;}
        private void Set(string phase,float fill,Color color,string detail){CurrentPhase=phase;phaseText.text=phase;phaseBar.fillAmount=Mathf.Clamp01(fill);phaseBar.color=color;accessibilityText.text=detail;}
    }
}
