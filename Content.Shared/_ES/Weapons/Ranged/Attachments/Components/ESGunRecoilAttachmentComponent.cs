using Robust.Shared.GameStates;

namespace Content.Shared._ES.Weapons.Ranged.Attachments.Components;

/// <summary>Changes the recoil and spread of the gun holding this attachment.</summary>
[RegisterComponent, NetworkedComponent]
[Access(typeof(ESSharedGunAttachmentsSystem))]
public sealed partial class ESGunRecoilAttachmentComponent : Component
{
    [DataField] public float RecoilRecoveryModifier = 1f;
    [DataField] public float RecoilIncreaseModifier = 1f;
    [DataField] public float MinSpreadModifier = 1f;
    [DataField] public float MaxSpreadModifier = 1f;
}
