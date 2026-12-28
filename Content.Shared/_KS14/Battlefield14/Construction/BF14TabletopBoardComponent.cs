using Robust.Shared.Prototypes;

namespace Content.Shared._KS14.Battlefield14.Construction;

/// <summary>The tabletop console produced when this board is installed in a tabletop frame.</summary>
[RegisterComponent]
public sealed partial class BF14TabletopBoardComponent : Component
{
    [DataField(required: true)]
    public EntProtoId Prototype;
}
