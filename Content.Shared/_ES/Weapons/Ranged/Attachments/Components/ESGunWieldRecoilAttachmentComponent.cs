using Robust.Shared.GameStates;

namespace Content.Shared._ES.Weapons.Ranged.Attachments.Components;

/// <summary>Changes the wielded recoil and spread bonus of the gun holding this attachment.</summary>
[RegisterComponent, NetworkedComponent]
[Access(typeof(ESSharedGunAttachmentsSystem))]
public sealed partial class ESGunWieldRecoilAttachmentComponent : Component
{
    [DataField] public float WieldRecoilRecoveryModifier = 1f;
    [DataField] public float WieldRecoilIncreaseModifier = 1f;
    [DataField] public float WieldMinSpreadModifier = 1f;
    [DataField] public float WieldMaxSpreadModifier = 1f;
}
