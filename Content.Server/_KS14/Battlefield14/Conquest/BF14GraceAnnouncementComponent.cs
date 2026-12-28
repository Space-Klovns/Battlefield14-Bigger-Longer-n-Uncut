namespace Content.Server._KS14.Battlefield14.Conquest;

/// <summary>Announces a localized Battlefield14 grace-period message when the entity starts.</summary>
[RegisterComponent, Access(typeof(BF14GraceAnnouncementSystem))]
public sealed partial class BF14GraceAnnouncementComponent : Component
{
    [DataField(required: true)]
    public LocId Message;
}
