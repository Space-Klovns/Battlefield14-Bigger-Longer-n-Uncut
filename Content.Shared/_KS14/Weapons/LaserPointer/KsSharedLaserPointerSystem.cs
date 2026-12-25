using System.Linq;
using System.Numerics;
using Content.Shared.Damage.Components;
using Content.Shared.Hands.EntitySystems;
using Content.Shared.Standing;
using Content.Shared.Wieldable;
using Content.Shared.Wieldable.Components;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Network;
using Robust.Shared.Physics;
using Robust.Shared.Physics.Systems;
using Robust.Shared.Serialization;
using Robust.Shared.Timing;
using Robust.Shared.Utility;

namespace Content.Shared._KS14.Weapons.LaserPointer;

public abstract partial class KsSharedLaserPointerSystem : EntitySystem
{
    [Dependency] protected readonly IGameTiming Timing = default!;
    [Dependency] private readonly INetManager _net = default!;
    [Dependency] private readonly SharedHandsSystem _hands = default!;
    [Dependency] private readonly SharedAudioSystem _audio = default!;
    [Dependency] private readonly SharedTransformSystem _transform = default!;
    [Dependency] private readonly SharedPhysicsSystem _physics = default!;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<LaserPointerComponent, ItemWieldedEvent>(OnWield);
        SubscribeLocalEvent<LaserPointerComponent, ItemUnwieldedEvent>(OnUnwield);
        SubscribeAllEvent<KsLaserPointerAimEvent>(OnAim);
    }

    private void OnWield(Entity<LaserPointerComponent> ent, ref ItemWieldedEvent args)
    {
        _audio.PlayPredicted(ent.Comp.Sound, ent, args.User);
    }

    private void OnUnwield(Entity<LaserPointerComponent> ent, ref ItemUnwieldedEvent args)
    {
        SetBeam(ent, false, default, default, ent.Comp.DefaultColor);
    }

    private void OnAim(KsLaserPointerAimEvent msg, EntitySessionEventArgs args)
    {
        if (args.SenderSession.AttachedEntity is not { } user ||
            !TryGetEntity(msg.Pointer, out var pointer) || pointer == null ||
            !_hands.IsHolding(user, pointer.Value) ||
            !TryComp<LaserPointerComponent>(pointer, out var laser) ||
            !TryComp<WieldableComponent>(pointer, out var wieldable))
            return;

        if (msg.Direction is { } direction &&
            (!float.IsFinite(direction.X) || !float.IsFinite(direction.Y) ||
             Math.Abs(direction.X) > 1000000f || Math.Abs(direction.Y) > 1000000f))
            return;

        if (_net.IsServer && laser.LastAimTick == Timing.CurTick)
            return;
        laser.LastAimTick = Timing.CurTick;

        EntityUid? hovered = null;
        if (msg.Hovered != null && TryGetEntity(msg.Hovered, out var candidate) && candidate != user)
            hovered = candidate;

        laser.LastNetworkEventTime = Timing.CurTime;
        UpdateBeam((pointer.Value, laser), wieldable, Transform(pointer.Value), msg.Direction, hovered);
    }

    protected void UpdateBeam(Entity<LaserPointerComponent> ent, WieldableComponent wieldable,
        TransformComponent xform, Vector2? direction, EntityUid? targetedEntity)
    {
        if (!wieldable.Wielded || !TryComp<TransformComponent>(xform.ParentUid, out var parent))
        {
            SetBeam(ent, false, default, default, ent.Comp.DefaultColor);
            return;
        }

        var (pos, rot) = _transform.GetWorldPositionRotation(parent);
        var dir = direction ?? rot.ToWorldVec();
        if (dir.LengthSquared() < 0.0001f)
        {
            SetBeam(ent, false, default, default, ent.Comp.DefaultColor);
            return;
        }

        var normalized = dir.Normalized();
        var lying = TryComp<StandingStateComponent>(xform.ParentUid, out var standing) && !standing.Standing;
        var requiresTargetQuery = GetEntityQuery<RequireProjectileTargetComponent>();
        var ray = new CollisionRay(pos, normalized, ent.Comp.CollisionMask);
        var hit = _physics.IntersectRay(xform.MapID, ray, 15f, xform.ParentUid, false)
            .OrderBy(x => x.Distance)
            .FirstOrNull(x => x.HitEntity == targetedEntity || lying ||
                !requiresTargetQuery.TryComp(x.HitEntity, out var requiresTarget) || !requiresTarget.Active);
        var length = hit?.Distance ?? 15f;
        var color = hit?.HitEntity == targetedEntity && targetedEntity != null ? ent.Comp.TargetedColor : ent.Comp.DefaultColor;
        SetBeam(ent, true, pos, pos + normalized * length, color);
    }

    private void SetBeam(Entity<LaserPointerComponent> ent, bool visible, Vector2 start, Vector2 end, Color color)
    {
        if (ent.Comp.BeamVisible == visible && ent.Comp.BeamStart == start && ent.Comp.BeamEnd == end && ent.Comp.BeamColor == color)
            return;

        ent.Comp.BeamVisible = visible;
        ent.Comp.BeamStart = start;
        ent.Comp.BeamEnd = end;
        ent.Comp.BeamColor = color;
        Dirty(ent);
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);
        if (!_net.IsServer)
            return;

        var query = EntityQueryEnumerator<LaserPointerComponent, WieldableComponent, TransformComponent>();
        while (query.MoveNext(out var uid, out var laser, out var wieldable, out var xform))
        {
            if (!wieldable.Wielded || Timing.CurTime - laser.LastNetworkEventTime < laser.MaxDelayBetweenNetworkEvents)
                continue;

            UpdateBeam((uid, laser), wieldable, xform, null, null);
        }
    }
}

[Serializable, NetSerializable]
public sealed class KsLaserPointerAimEvent(NetEntity pointer, NetEntity? hovered, Vector2? direction) : EntityEventArgs
{
    public NetEntity Pointer = pointer;
    public NetEntity? Hovered = hovered;
    public Vector2? Direction = direction;
}
