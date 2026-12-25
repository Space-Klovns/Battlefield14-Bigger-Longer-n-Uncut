using Content.Shared._KS14.Weapons.LaserPointer;
using Robust.Client.Graphics;
using Robust.Shared.Enums;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;
using DrawDepth = Content.Shared.DrawDepth.DrawDepth;

namespace Content.Client._KS14.Weapons.LaserPointer;

public sealed class KsLaserPointerOverlay : Overlay
{
    public override OverlaySpace Space => OverlaySpace.WorldSpaceEntities;
    private readonly IEntityManager _entities;
    private readonly ShaderInstance _unshaded;

    public KsLaserPointerOverlay(IEntityManager entities, IPrototypeManager prototypes)
    {
        ZIndex = (int) DrawDepth.Effects;
        _entities = entities;
        _unshaded = prototypes.Index<ShaderPrototype>("unshaded").Instance();
    }

    protected override bool BeforeDraw(in OverlayDrawArgs args) => args.MapId != MapId.Nullspace && args.Viewport.Eye != null;

    protected override void DisposeBehavior()
    {
        _unshaded.Dispose();
        base.DisposeBehavior();
    }

    protected override void Draw(in OverlayDrawArgs args)
    {
        var query = _entities.EntityQueryEnumerator<LaserPointerComponent, TransformComponent>();
        args.WorldHandle.UseShader(_unshaded);
        while (query.MoveNext(out _, out var laser, out var xform))
        {
            if (!laser.BeamVisible || xform.MapID != args.MapId)
                continue;

            args.WorldHandle.DrawLine(laser.BeamStart, laser.BeamEnd, laser.BeamColor);
        }
        args.WorldHandle.UseShader(null);
    }
}
