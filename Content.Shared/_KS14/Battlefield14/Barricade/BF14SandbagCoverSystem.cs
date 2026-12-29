using Content.Shared.Projectiles;
using Robust.Shared.Physics.Events;

namespace Content.Shared._KS14.Battlefield14.Barricade;

/// <summary>
/// Adapts the source sandbag barricade's bidirectional, 2.5-tile firing clearance.
/// Other projectiles collide with the barricade normally.
/// </summary>
public sealed partial class BF14SandbagCoverSystem : EntitySystem
{
    [Dependency] private readonly SharedTransformSystem _transform = default!;

    [SubscribeLocalEvent]
    private void OnPreventCollide(Entity<BF14SandbagCoverComponent> barricade, ref PreventCollideEvent args)
    {
        if (args.Cancelled ||
            !TryComp<ProjectileComponent>(args.OtherEntity, out var projectile) ||
            projectile.Shooter is not { } shooter ||
            !Exists(shooter))
            return;

        var shooterDirection = _transform.GetWorldRotation(shooter).GetCardinalDir();
        var coverDirection = _transform.GetWorldRotation(barricade).GetCardinalDir();
        var opposite = (Direction)(((int)coverDirection + 4) % 8);
        if (shooterDirection != coverDirection && shooterDirection != opposite)
            return;

        if (Transform(shooter).Coordinates.TryDistance(EntityManager, Transform(barricade).Coordinates, out var distance) &&
            distance <= 2.5f)
            args.Cancelled = true;
    }
}
