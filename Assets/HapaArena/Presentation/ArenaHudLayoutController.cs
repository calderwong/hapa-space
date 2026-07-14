using System;
using UnityEngine;

namespace Hapa.Arena.Presentation
{
    [DisallowMultipleComponent]
    public sealed class ArenaHudLayoutController : MonoBehaviour
    {
        public const float MinimumProtectedCenterRatio=.45f;
        public const float FoundationWidth=1600f;
        public const float PlanningWidth=430f;
        public const float InspectorWidth=380f;
        public const float OuterMargin=24f;

        [SerializeField] private RectTransform planningRail;
        [SerializeField] private RectTransform inspectorRail;
        [SerializeField] private RectTransform replayTransport;

        public float ProtectedCenterRatio => CalculateProtectedCenterRatio(FoundationWidth,PlanningWidth,InspectorWidth,OuterMargin);

        public void Configure(RectTransform planning,RectTransform inspector,RectTransform replay)
        {
            planningRail=planning;inspectorRail=inspector;replayTransport=replay;Validate();ApplyFoundationLayout();
        }

        public void Validate()
        {
            if(planningRail==null||inspectorRail==null||replayTransport==null)throw new InvalidOperationException("HUD layout requires planning, inspector, and replay regions.");
            if(ProtectedCenterRatio<MinimumProtectedCenterRatio)throw new InvalidOperationException("HUD violates protected tactical center ratio.");
        }

        public void ApplyFoundationLayout()
        {
            planningRail.sizeDelta=new Vector2(PlanningWidth,planningRail.sizeDelta.y);
            inspectorRail.sizeDelta=new Vector2(InspectorWidth,inspectorRail.sizeDelta.y);
            replayTransport.sizeDelta=new Vector2(760f,replayTransport.sizeDelta.y);
        }

        public static float CalculateProtectedCenterRatio(float width,float leftWidth,float rightWidth,float combinedOuterMargin)
        {
            if(width<=0f)throw new ArgumentOutOfRangeException(nameof(width));
            return Mathf.Clamp01((width-leftWidth-rightWidth-combinedOuterMargin)/width);
        }
    }
}
