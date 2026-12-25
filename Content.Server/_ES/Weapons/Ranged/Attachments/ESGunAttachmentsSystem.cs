using System.Linq;
using Content.Shared._ES.Weapons.Ranged.Attachments;
using Content.Shared._ES.Weapons.Ranged.Attachments.Components;
using Content.Server.Movement.Systems;
using Content.Shared.Hands.EntitySystems;
using Content.Shared.Wieldable.Components;
using Robust.Shared.Containers;

namespace Content.Server._ES.Weapons.Ranged.Attachments;

public sealed class ESGunAttachmentsSystem : ESSharedGunAttachmentsSystem
{
    [Dependency] private ContentEyeSystem _eye = default!;
    [Dependency] private SharedContainerSystem _containers = default!;
    [Dependency] private SharedHandsSystem _hands = default!;

    protected override void OnEntInsertedIntoContainer(Entity<ESAttachableGunComponent> ent, ref EntInsertedIntoContainerMessage args)
    {
        base.OnEntInsertedIntoContainer(ent, ref args);
        RefreshHolderPvs(ent, args.Container.ID);
    }

    protected override void OnEntRemovedFromContainer(Entity<ESAttachableGunComponent> ent, ref EntRemovedFromContainerMessage args)
    {
        base.OnEntRemovedFromContainer(ent, ref args);
        RefreshHolderPvs(ent, args.Container.ID);
    }

    // BF14-BLU: a scope can change the holder's visible area while the gun is already wielded.
    private void RefreshHolderPvs(Entity<ESAttachableGunComponent> ent, string containerId)
    {
        if (!ent.Comp.Slots.Any(slot => slot.ContainerId == containerId))
            return;
        if (!TryComp<WieldableComponent>(ent, out var wieldable) || !wieldable.Wielded)
            return;
        if (!_containers.TryGetContainingContainer(ent.Owner, out var holderContainer) ||
            holderContainer == null || !_hands.IsHolding(holderContainer.Owner, ent.Owner))
            return;

        _eye.UpdatePvsScale(holderContainer.Owner);
    }
}
