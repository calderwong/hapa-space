using System;
using UnityEngine;
using UnityEngine.UI;

namespace Hapa.Arena.Presentation
{
    [DisallowMultipleComponent]
    public sealed class ArenaPlanningPanel:MonoBehaviour
    {
        [SerializeField] private Button intentCycleButton;[SerializeField] private Button frontCycleButton;[SerializeField] private Text intentValueText;[SerializeField] private Text frontValueText;[SerializeField] private Button publishIntentButton;[SerializeField] private Button saveDraftButton;[SerializeField] private Button proposeSharedButton;[SerializeField] private Button lockButton;[SerializeField] private Button inspectAfterLockButton;[SerializeField] private Text publicIntentText;[SerializeField] private Text privateOrderText;[SerializeField] private Text costPreviewText;[SerializeField] private Text sharedProposalText;[SerializeField] private Text timingText;
        private static readonly string[] Intents={"Attack","Hold","Rotate","Protect","Objective","Withdraw"};private static readonly string[] Fronts={"Forge","Artifact","Archive"};private int intentIndex,frontIndex;
        private float planningStarted,lastInteraction;private bool locked,initialized;public bool IsLocked=>locked;public string PublicIntent=>publicIntentText?.text??string.Empty;public string PrivateOrder=>privateOrderText?.text??string.Empty;
        public void Configure(Button intentCycle,Button frontCycle,Text intentValue,Text frontValue,Button publish,Button save,Button propose,Button lockOrder,Button inspect,Text publicIntent,Text privateOrder,Text costPreview,Text sharedProposal,Text timing){intentCycleButton=intentCycle;frontCycleButton=frontCycle;intentValueText=intentValue;frontValueText=frontValue;publishIntentButton=publish;saveDraftButton=save;proposeSharedButton=propose;lockButton=lockOrder;inspectAfterLockButton=inspect;publicIntentText=publicIntent;privateOrderText=privateOrder;costPreviewText=costPreview;sharedProposalText=sharedProposal;timingText=timing;}
        private void Start()=>Initialize();
        public void Initialize(){if(initialized)return;Validate();initialized=true;planningStarted=Time.unscaledTime;lastInteraction=planningStarted;intentCycleButton.onClick.AddListener(CycleIntent);frontCycleButton.onClick.AddListener(CycleFront);publishIntentButton.onClick.AddListener(PublishIntent);saveDraftButton.onClick.AddListener(SaveDraft);proposeSharedButton.onClick.AddListener(ProposeShared);lockButton.onClick.AddListener(LockMine);inspectAfterLockButton.onClick.AddListener(InspectAfterLock);intentValueText.text=Intents[0];frontValueText.text=Fronts[0];RenderTiming();}
        private void Update(){if(!locked)RenderTiming();}
        public void Validate(){if(intentCycleButton==null||frontCycleButton==null||intentValueText==null||frontValueText==null||publishIntentButton==null||saveDraftButton==null||proposeSharedButton==null||lockButton==null||inspectAfterLockButton==null)throw new InvalidOperationException("Planning controls are incomplete.");if(publicIntentText==null||privateOrderText==null||costPreviewText==null||sharedProposalText==null||timingText==null)throw new InvalidOperationException("Planning text is incomplete.");}
        public void CycleIntent(){if(locked)return;intentIndex=(intentIndex+1)%Intents.Length;intentValueText.text=Intents[intentIndex];lastInteraction=Time.unscaledTime;}
        public void CycleFront(){if(locked)return;frontIndex=(frontIndex+1)%Fronts.Length;frontValueText.text=Fronts[frontIndex];lastInteraction=Time.unscaledTime;}
        public void PublishIntent(){if(locked)return;lastInteraction=Time.unscaledTime;publicIntentText.text=$"TEAM INTENT // seat-a {Intents[intentIndex].ToUpperInvariant()} {Fronts[frontIndex].ToUpperInvariant()}\nExact path and target remain private.";}
        public void SaveDraft(){if(locked)return;lastInteraction=Time.unscaledTime;privateOrderText.text=$"MY EXACT ORDER // MOVE toward {Fronts[frontIndex]}; use Skill only if target enters range.";costPreviewText.text="SERVER PREVIEW // Energy 2 + Bandwidth 1 // PASS\nFailure preview: insufficient resources would block Lock.";}
        public void ProposeShared(){if(locked)return;lastInteraction=Time.unscaledTime;sharedProposalText.text="SHARED PROPOSAL // Reserve 2 Bandwidth\n1/2 approvals // NOT SPENT";}
        public void LockMine(){if(locked||!privateOrderText.text.Contains("MY EXACT ORDER"))return;locked=true;lastInteraction=Time.unscaledTime;intentCycleButton.interactable=false;frontCycleButton.interactable=false;publishIntentButton.interactable=false;saveDraftButton.interactable=false;proposeSharedButton.interactable=false;lockButton.interactable=false;timingText.text=$"LOCKED // {Time.unscaledTime-planningStarted:0.0}s planning // target <90s\nInspection remains available; exact order cannot be rewritten.";}
        public void InspectAfterLock(){lastInteraction=Time.unscaledTime;sharedProposalText.text="NO-DEAD-TIME // Allies · Front scores · Prior Pulse · Why remain inspectable.\nEnemy exact Orders remain hidden until Reveal.";}
        private void RenderTiming()
        {
            var elapsed = Time.unscaledTime - planningStarted;
            var idle = Time.unscaledTime - lastInteraction;
            timingText.text = $"PLAN {elapsed:0.0}s / 90s target // IDLE {idle:0.0}s";
        }
    }
}
