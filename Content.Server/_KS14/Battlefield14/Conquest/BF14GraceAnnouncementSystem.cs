using Content.Server._KS14.Announcements;
using Content.Shared._KS14.PopupLocalization;
using Robust.Shared.Audio;
using Robust.Shared.Player;

namespace Content.Server._KS14.Battlefield14.Conquest;

public sealed partial class BF14GraceAnnouncementSystem : EntitySystem
{
    [Dependency] private readonly KsAnnouncementSystem _announcements = default!;

    [SubscribeLocalEvent]
    private void OnMapInit(Entity<BF14GraceAnnouncementComponent> ent, ref MapInitEvent args)
    {
        _announcements.Announce(Filter.Broadcast(), "bf14-grace-announcement-sender",
            KsPopupMessage.Create(ent.Comp.Message), new SoundPathSpecifier("/Audio/Announcements/bloblarm.ogg"));
    }
}
