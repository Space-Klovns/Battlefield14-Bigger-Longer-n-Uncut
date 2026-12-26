using Content.Shared._KS14.Battlefield14.Conquest;

namespace Content.Server._KS14.Battlefield14.Conquest;

/// <summary>A point captured by a uniformed faction in the Battlefield14 conquest mode.</summary>
[RegisterComponent, Access(typeof(BF14ConquestSystem))]
public sealed partial class BF14ConquestPointComponent : Component
{
    [DataField]
    public BF14ConquestFaction Owner = BF14ConquestFaction.Invalid;

    /// <summary>Tickets per second while held.</summary>
    [DataField]
    public float TicketValue = 1f;

    [DataField]
    public TimeSpan CaptureTime = TimeSpan.FromSeconds(10);
}
