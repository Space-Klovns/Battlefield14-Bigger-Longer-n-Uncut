using Content.Server._KS14.Announcements;
using Content.Server.Popups;
using Content.Server.RoundEnd;
using Content.Shared._KS14.Battlefield14.Conquest;
using Content.Shared._KS14.PopupLocalization;
using Content.Shared.DoAfter;
using Content.Shared.Interaction;
using Content.Shared.Popups;
using Content.Shared.Station.Components;
using Content.Shared.Verbs;
using Robust.Shared.Player;
using Robust.Shared.Map;
using Robust.Shared.Timing;

namespace Content.Server._KS14.Battlefield14.Conquest;

/// <summary>Battlefield14's uniform-controlled capture points and ticket scoring.</summary>
public sealed partial class BF14ConquestSystem : EntitySystem
{
    [Dependency] private readonly SharedDoAfterSystem _doAfter = default!;
    [Dependency] private readonly PopupSystem _popup = default!;
    [Dependency] private readonly KsAnnouncementSystem _announcements = default!;
    [Dependency] private readonly RoundEndSystem _roundEnd = default!;
    [Dependency] private readonly IGameTiming _timing = default!;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<BF14ConquestPointComponent, ActivateInWorldEvent>(OnActivate);
        SubscribeLocalEvent<BF14ConquestPointComponent, GetVerbsEvent<ActivationVerb>>(OnGetVerbs);
        SubscribeLocalEvent<BF14ConquestPointComponent, BF14ConquestDoAfterEvent>(OnCaptured);
    }

    private void OnActivate(EntityUid uid, BF14ConquestPointComponent component, ActivateInWorldEvent args)
    {
        if (args.Handled)
            return;

        if (TryStartCapture(uid, component, args.User))
            args.Handled = true;
    }

    private void OnGetVerbs(EntityUid uid, BF14ConquestPointComponent component, GetVerbsEvent<ActivationVerb> args)
    {
        if (!args.CanAccess || !args.CanInteract)
            return;

        args.Verbs.Add(new ActivationVerb
        {
            Text = Loc.GetString("bf14-conquest-capture-verb"),
            Act = () => TryStartCapture(uid, component, args.User),
        });
    }

    private bool TryStartCapture(EntityUid uid, BF14ConquestPointComponent point, EntityUid user)
    {
        if (!TryComp<BF14ConquestFactionComponent>(user, out var faction) || faction.Faction == BF14ConquestFaction.Invalid)
        {
            _popup.PopupEntity(KsPopupMessage.Create("bf14-conquest-no-faction"), uid, user, PopupType.SmallCaution);
            return false;
        }

        if (point.Owner == faction.Faction)
        {
            _popup.PopupEntity(KsPopupMessage.Create("bf14-conquest-already-owned"), uid, user, PopupType.SmallCaution);
            return false;
        }

        var args = new DoAfterArgs(EntityManager, user, point.CaptureTime, new BF14ConquestDoAfterEvent(), target: uid, eventTarget: uid)
        {
            BreakOnDamage = true,
            BreakOnMove = true,
            MovementThreshold = 0.5f,
            CancelDuplicate = true,
        };
        if (!_doAfter.TryStartDoAfter(args))
            return false;

        _popup.PopupEntity(KsPopupMessage.Create("bf14-conquest-started"), uid, user);
        return true;
    }

    private void OnCaptured(EntityUid uid, BF14ConquestPointComponent point, BF14ConquestDoAfterEvent args)
    {
        if (args.Cancelled || !TryComp<BF14ConquestFactionComponent>(args.User, out var faction) ||
            faction.Faction == BF14ConquestFaction.Invalid || point.Owner == faction.Faction)
            return;

        point.Owner = faction.Faction;
        var metadata = MetaData(uid);
        var pointName = metadata.EntityPrototype is { } prototype && metadata.EntityName == prototype.Name
            ? (object) new KsPopupPrototypeName(prototype.ID)
            : metadata.EntityName;
        _announcements.AnnounceLine(Filter.Broadcast(),
            KsPopupMessage.Create("bf14-conquest-captured", ("point", pointName), ("faction", faction.Faction)), null, Color.Yellow);
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);
        var managers = EntityQueryEnumerator<BF14ConquestManagerComponent, TransformComponent>();
        while (managers.MoveNext(out var managerUid, out var manager, out var managerTransform))
        {
            if (!manager.Enabled)
                continue;

            TryComp<StationDataComponent>(managerUid, out var station);
            var points = EntityQueryEnumerator<BF14ConquestPointComponent, TransformComponent>();
            while (points.MoveNext(out _, out var point, out var pointTransform))
            {
                if (point.Owner == BF14ConquestFaction.Invalid ||
                    !IsOnManagerMap(pointTransform.MapID, managerTransform, station))
                    continue;

                manager.Tickets.TryAdd(point.Owner, 1f);
                manager.Tickets[point.Owner] += point.TicketValue * frameTime;
            }

            if (manager.Tickets.Count == 0)
                continue;

            if (manager.NextCheck == null)
                manager.NextCheck = _timing.CurTime + manager.CheckFrequency;
            else if (_timing.CurTime >= manager.NextCheck.Value)
            {
                manager.Tickets.TryGetValue(BF14ConquestFaction.Nato, out var nato);
                manager.Tickets.TryGetValue(BF14ConquestFaction.Warpact, out var pact);
                _announcements.AnnounceLine(Filter.Broadcast(), KsPopupMessage.Create("bf14-conquest-standings",
                    ("nato", MathF.Floor(nato)), ("pact", MathF.Floor(pact)), ("target", manager.MaxTickets)), null, Color.Yellow);
                manager.NextCheck = _timing.CurTime + manager.CheckFrequency;
            }

            foreach (var (faction, tickets) in manager.Tickets)
            {
                if (tickets < manager.MaxTickets)
                    continue;

                manager.Enabled = false;
                _announcements.AnnounceLine(Filter.Broadcast(),
                    KsPopupMessage.Create("bf14-conquest-winner", ("faction", faction)), null, Color.Yellow);
                _roundEnd.EndRound(TimeSpan.FromMinutes(2));
                break;
            }
        }
    }

    /// <summary>
    /// Source BF14 maps put the manager on the station, which has no map transform. Its grids identify the maps it owns.
    /// Managers placed directly on a map also work, which is useful for maps without a station.
    /// </summary>
    private bool IsOnManagerMap(MapId pointMap, TransformComponent managerTransform, StationDataComponent? station)
    {
        if (pointMap == MapId.Nullspace)
            return false;

        if (managerTransform.MapID == pointMap)
            return true;

        if (station == null)
            return false;

        foreach (var grid in station.Grids)
        {
            if (TryComp<TransformComponent>(grid, out var gridTransform) && gridTransform.MapID == pointMap)
                return true;
        }

        return false;
    }
}
