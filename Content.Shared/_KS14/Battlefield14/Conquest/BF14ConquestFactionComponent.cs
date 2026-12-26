namespace Content.Shared._KS14.Battlefield14.Conquest;

/// <summary>
/// The side a wearer may capture Battlefield14 conquest points for.
/// Uniforms grant this component while worn.
/// </summary>
[RegisterComponent]
public sealed partial class BF14ConquestFactionComponent : Component
{
    [DataField]
    public BF14ConquestFaction Faction = BF14ConquestFaction.Invalid;
}

public enum BF14ConquestFaction : byte
{
    Nato,
    Warpact,
    Invalid,
}
