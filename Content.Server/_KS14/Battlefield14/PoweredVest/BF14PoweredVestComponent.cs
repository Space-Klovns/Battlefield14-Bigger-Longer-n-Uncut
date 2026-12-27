using Content.Shared.Damage;

namespace Content.Server._KS14.Battlefield14.PoweredVest;

/// <summary>Connects a worn BF14 powered vest to its wearer and its rechargeable shield.</summary>
[RegisterComponent]
public sealed partial class BF14PoweredVestComponent : Component
{
    [DataField(required: true)]
    public DamageModifierSet ShieldModifier = default!;

    [DataField(required: true)]
    public DamageModifierSet WearerModifier = default!;

    [DataField]
    public float DischargedRechargeRate = 4f;

    [DataField]
    public float ChargedRechargeRate = 5f;

    [ViewVariables]
    public bool Discharged;
}

/// <summary>The powered vest currently equipped by this entity.</summary>
[RegisterComponent]
public sealed partial class BF14PoweredVestWearerComponent : Component
{
    [ViewVariables]
    public EntityUid? Vest;
}
