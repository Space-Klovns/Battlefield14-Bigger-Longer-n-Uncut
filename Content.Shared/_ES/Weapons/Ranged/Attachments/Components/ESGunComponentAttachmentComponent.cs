using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._ES.Weapons.Ranged.Attachments.Components;

/// <summary>Components temporarily applied to a gun while this attachment is fitted.</summary>
[RegisterComponent, NetworkedComponent]
[Access(typeof(ESSharedGunAttachmentsSystem))]
public sealed partial class ESGunComponentAttachmentComponent : Component
{
    [DataField("component", required: true), AlwaysPushInheritance]
    public ComponentRegistry Components { get; private set; } = new();
}
