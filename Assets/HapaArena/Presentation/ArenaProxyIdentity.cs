using System;
using UnityEngine;

namespace Hapa.Arena.Presentation
{
    public enum ArenaAvatarRole { Vanguard, Controller, Support, Carry, Roamer }
    public enum ArenaAvatarProxyState { Idle, Selected, Threatened, Disabled }
    public enum ArenaShipClass { Escort, Specialist, Capital }
    public enum ArenaShipProxyState { Active, Damaged, Disabled, Recalling }

    [DisallowMultipleComponent]
    public sealed class ArenaAvatarProxyIdentity : MonoBehaviour
    {
        [SerializeField] private string sourceCardId;
        [SerializeField] private string teamId;
        [SerializeField] private ArenaAvatarRole role;
        [SerializeField] private ArenaAvatarProxyState state;
        [SerializeField] private Renderer stateBase;
        [SerializeField] private Renderer identityCore;
        [SerializeField] private Transform facingAnchor;
        [SerializeField] private Transform sponsorAnchor;
        private MaterialPropertyBlock properties;

        public string SourceCardId=>sourceCardId;
        public string TeamId=>teamId;
        public ArenaAvatarRole Role=>role;
        public ArenaAvatarProxyState State=>state;
        public Transform FacingAnchor=>facingAnchor;
        public Transform SponsorAnchor=>sponsorAnchor;
        public string SilhouetteKey=>Profile(role);

        public void Configure(string cardId,string team,ArenaAvatarRole avatarRole,Renderer baseRenderer,Renderer core,Transform facing,Transform sponsor)
        {sourceCardId=cardId;teamId=team;role=avatarRole;stateBase=baseRenderer;identityCore=core;facingAnchor=facing;sponsorAnchor=sponsor;Validate();ApplyState(ArenaAvatarProxyState.Idle);}

        public void Validate()
        {if(string.IsNullOrWhiteSpace(sourceCardId)||string.IsNullOrWhiteSpace(teamId)||stateBase==null||identityCore==null||facingAnchor==null||sponsorAnchor==null)throw new InvalidOperationException("Avatar proxy identity contract is incomplete.");}

        public void ApplyState(ArenaAvatarProxyState value)
        {
            Validate();state=value;transform.localRotation=value==ArenaAvatarProxyState.Disabled?Quaternion.Euler(0,0,18f):Quaternion.identity;
            var color=value switch{ArenaAvatarProxyState.Selected=>ArenaVisualTheme.Confirmed,ArenaAvatarProxyState.Threatened=>ArenaVisualTheme.Warning,ArenaAvatarProxyState.Disabled=>ArenaVisualTheme.Disabled,_=>ArenaVisualTheme.Team(teamId)};
            properties??=new MaterialPropertyBlock();properties.Clear();properties.SetColor("_BaseColor",color);properties.SetColor("_Color",color);stateBase.SetPropertyBlock(properties);
            properties.Clear();properties.SetColor("_BaseColor",value==ArenaAvatarProxyState.Disabled?ArenaVisualTheme.Disabled:ArenaVisualTheme.Team(teamId));properties.SetColor("_Color",value==ArenaAvatarProxyState.Disabled?ArenaVisualTheme.Disabled:ArenaVisualTheme.Team(teamId));identityCore.SetPropertyBlock(properties);
        }

        public static string Profile(ArenaAvatarRole value)=>value switch{ArenaAvatarRole.Vanguard=>"wide-forward-crest",ArenaAvatarRole.Controller=>"tall-radial-halo",ArenaAvatarRole.Support=>"lateral-shelter-wings",ArenaAvatarRole.Carry=>"narrow-directional-spine",_=>"compact-asymmetric-crown"};
    }

    [DisallowMultipleComponent]
    public sealed class ArenaShipProxyIdentity : MonoBehaviour
    {
        [SerializeField] private string sourceCardId;
        [SerializeField] private string sponsorAvatarId;
        [SerializeField] private string teamId;
        [SerializeField] private ArenaShipClass shipClass;
        [SerializeField] private ArenaShipProxyState state;
        [SerializeField] private Renderer hull;
        [SerializeField] private Renderer drive;
        [SerializeField] private Transform sponsorAnchor;
        private MaterialPropertyBlock properties;

        public string SourceCardId=>sourceCardId;
        public string SponsorAvatarId=>sponsorAvatarId;
        public ArenaShipClass ShipClass=>shipClass;
        public ArenaShipProxyState State=>state;
        public Transform SponsorAnchor=>sponsorAnchor;
        public string SilhouetteKey=>Profile(shipClass);

        public void Configure(string cardId,string sponsorId,string team,ArenaShipClass kind,Renderer hullRenderer,Renderer driveRenderer,Transform sponsor)
        {sourceCardId=cardId;sponsorAvatarId=sponsorId;teamId=team;shipClass=kind;hull=hullRenderer;drive=driveRenderer;sponsorAnchor=sponsor;Validate();ApplyState(ArenaShipProxyState.Active);}

        public void Validate()
        {if(string.IsNullOrWhiteSpace(sourceCardId)||string.IsNullOrWhiteSpace(sponsorAvatarId)||hull==null||drive==null||sponsorAnchor==null)throw new InvalidOperationException("Ship proxy identity contract is incomplete.");}

        public void ApplyState(ArenaShipProxyState value)
        {
            Validate();state=value;transform.localRotation=value==ArenaShipProxyState.Disabled?Quaternion.Euler(0,0,32f):value==ArenaShipProxyState.Recalling?Quaternion.Euler(0,45f,0):Quaternion.identity;
            var hullColor=value==ArenaShipProxyState.Disabled?ArenaVisualTheme.Disabled:value==ArenaShipProxyState.Damaged?ArenaVisualTheme.Warning:ArenaVisualTheme.Ship(teamId);
            properties??=new MaterialPropertyBlock();properties.Clear();properties.SetColor("_BaseColor",hullColor);properties.SetColor("_Color",hullColor);hull.SetPropertyBlock(properties);
            drive.enabled=value!=ArenaShipProxyState.Disabled;
        }

        public static string Profile(ArenaShipClass value)=>value switch{ArenaShipClass.Escort=>"compact-forward-autonomous",ArenaShipClass.Specialist=>"lateral-functional-module",_=>"wide-signature-capital"};
    }
}
