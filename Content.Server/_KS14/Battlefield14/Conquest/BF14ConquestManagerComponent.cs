using Content.Shared._KS14.Battlefield14.Conquest;

namespace Content.Server._KS14.Battlefield14.Conquest;

/// <summary>Scores conquest points on the same map until a faction reaches its ticket target.</summary>
[RegisterComponent, AutoGenerateComponentPause, Access(typeof(BF14ConquestSystem))]
public sealed partial class BF14ConquestManagerComponent : Component
{
    [DataField]
    public Dictionary<BF14ConquestFaction, float> Tickets = new();

    [DataField]
    public float MaxTickets = 1000;

    [DataField]
    public bool Enabled = true;

    [DataField]
    public TimeSpan CheckFrequency = TimeSpan.FromSeconds(30);

    [DataField, AutoPausedField]
    public TimeSpan? NextCheck;
}
