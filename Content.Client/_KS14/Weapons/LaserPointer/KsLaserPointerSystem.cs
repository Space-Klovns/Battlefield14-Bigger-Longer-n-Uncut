using System.Numerics;
using Content.Client._KS14.Graphics;
using Content.Client.Gameplay;
using Content.Client.Hands.Systems;
using Content.Shared._KS14.Weapons.LaserPointer;
using Content.Shared.CombatMode;
using Content.Shared.Damage.Components;
using Content.Shared.Hands.Components;
using Content.Shared.Wieldable.Components;
using Robust.Client.GameObjects;
using Robust.Client.Graphics;
using Robust.Client.Input;
using Robust.Client.Player;
using Robust.Client.State;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;

namespace Content.Client._KS14.Weapons.LaserPointer;

public sealed partial class KsLaserPointerSystem : KsSharedLaserPointerSystem
{
    [Dependency] private readonly IOverlayManager _overlay = default!;
    [Dependency] private readonly IPrototypeManager _prototypes = default!;
    [Dependency] private readonly IPlayerManager _player = default!;
    [Dependency] private readonly IEyeManager _eye = default!;
    [Dependency] private readonly IInputManager _input = default!;
    [Dependency] private readonly IStateManager _state = default!;
    [Dependency] private readonly TransformSystem _transform = default!;
    [Dependency] private readonly HandsSystem _hands = default!;

    public override void Initialize()
    {
        base.Initialize();
        _overlay.AddOverlay(new KsLaserPointerOverlay(EntityManager, _prototypes));
    }

    public override void Shutdown()
    {
        _overlay.KsRemoveAndDisposeOverlay<KsLaserPointerOverlay>();
        base.Shutdown();
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);
        if (!Timing.IsFirstTimePredicted || _player.LocalEntity is not { } player ||
            !TryComp<HandsComponent>(player, out var hands) ||
            !TryComp<TransformComponent>(player, out var xform))
            return;

        EntityUid? hovered = null;
        MapCoordinates? mousePos = null;
        if (_state.CurrentState is GameplayStateBase screen &&
            TryComp<CombatModeComponent>(player, out var combat) && combat.IsInCombatMode)
        {
            mousePos = _eye.PixelToMap(_input.MouseScreenPosition);
            if (mousePos.Value.MapId == MapId.Nullspace)
                mousePos = null;
            else if (screen.GetClickedEntity(mousePos.Value) is { } candidate && HasComp<DamageableComponent>(candidate))
                hovered = candidate;
        }

        Vector2? direction = mousePos == null ? null : mousePos.Value.Position - _transform.GetWorldPosition(xform);
        foreach (var held in _hands.EnumerateHeld((player, hands)))
        {
            if (!HasComp<LaserPointerComponent>(held) ||
                !TryComp<WieldableComponent>(held, out var wieldable) || !wieldable.Wielded)
                continue;

            RaisePredictiveEvent(new KsLaserPointerAimEvent(GetNetEntity(held), GetNetEntity(hovered), direction));
        }
    }
}
