using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Content.Shared._ES.Weapons.Ranged.Attachments.Components;
using Content.Shared.ActionBlocker;
using Content.Shared.Containers.ItemSlots;
using Content.Shared.Examine;
using Content.Shared.Hands.EntitySystems;
using Content.Shared.Interaction;
using Content.Shared.Localizations;
using Content.Shared.Weapons.Ranged.Components;
using Content.Shared.Weapons.Ranged.Events;
using Content.Shared.Weapons.Ranged.Systems;
using Content.Shared.Whitelist;
using Content.Shared.Wieldable; // BF14-BLU
using Robust.Shared.Containers;
using Robust.Shared.Network; // BF14-BLU
using Robust.Shared.Prototypes; // BF14-BLU
using Robust.Shared.Serialization.Manager; // BF14-BLU
using Robust.Shared.Utility;

namespace Content.Shared._ES.Weapons.Ranged.Attachments;

public abstract partial class ESSharedGunAttachmentsSystem : EntitySystem
{
    [Dependency] private ActionBlockerSystem _actionBlocker = default!;
    [Dependency] private SharedContainerSystem _container = default!;
    [Dependency] private EntityWhitelistSystem _entityWhitelist = default!;
    [Dependency] private SharedGunSystem _gun = default!;
    [Dependency] private SharedHandsSystem _hands = default!;
    // BF14-BLU: component-granting attachments are applied authoritatively and replicated with the gun.
    [Dependency] private INetManager _netManager = default!;
    [Dependency] private IComponentFactory _componentFactory = default!;
    [Dependency] private ISerializationManager _serializationManager = default!;

    private EntityQuery<ESGunAttachmentComponent> _attachmentQuery;

    // BF14-BLU: clients derive component settings from the fitted attachment prototypes after state application.
    private readonly HashSet<EntityUid> _clientComponentGuns = new();
    private readonly Dictionary<EntityUid, Dictionary<string, ClientComponentAttachment>> _clientComponentStates = new();

    private sealed class ClientComponentAttachment(EntityUid provider, IComponent component, IComponent original)
    {
        public EntityUid Provider = provider;
        public IComponent Component = component;
        public IComponent Original = original;
    }

    /// <inheritdoc/>
    public override void Initialize()
    {
        SubscribeLocalEvent<ESAttachableGunComponent, EntInsertedIntoContainerMessage>(OnEntInsertedIntoContainer);
        SubscribeLocalEvent<ESAttachableGunComponent, EntRemovedFromContainerMessage>(OnEntRemovedFromContainer);
        SubscribeLocalEvent<ESAttachableGunComponent, ComponentShutdown>(OnAttachableShutdown); // BF14-BLU
        SubscribeLocalEvent<ESAttachableGunComponent, GunRefreshModifiersEvent>(OnGunRefreshModifiers, before: [typeof(SharedWieldableSystem)]); // BF14-BLU: apply gun modifiers before the wield bonus
        SubscribeLocalEvent<ESAttachableGunComponent, ESGunWieldModifiersEvent>(OnGunWieldModifiers); // BF14-BLU
        SubscribeLocalEvent<ESAttachableGunComponent, InteractUsingEvent>(OnAfterInteract, before: [typeof(ItemSlotsSystem)]);
        SubscribeLocalEvent<ESAttachableGunComponent, ExaminedEvent>(OnExamined);

        SubscribeAllEvent<ESAttachableGunModifySlotEvent>(OnAttachableGunModifySlots);

        SubscribeLocalEvent<ESGunSoundAttachmentComponent, GunRefreshModifiersEvent>(OnGunSoundRefreshModifiers, before: [typeof(SharedWieldableSystem)]); // BF14-BLU: ordering must match the gun subscription
        // BF14-BLU: Battlefield14 recoil modifiers.
        SubscribeLocalEvent<ESGunRecoilAttachmentComponent, GunRefreshModifiersEvent>(OnGunRecoilRefreshModifiers, before: [typeof(SharedWieldableSystem)]);
        SubscribeLocalEvent<ESGunWieldRecoilAttachmentComponent, ESGunWieldModifiersEvent>(OnGunWieldRecoilModifiers);
        SubscribeLocalEvent<ESGunRecoilAttachmentComponent, ExaminedEvent>(OnRecoilAttachmentExamined);
        SubscribeLocalEvent<ESGunWieldRecoilAttachmentComponent, ExaminedEvent>(OnWieldRecoilAttachmentExamined);

        _attachmentQuery = GetEntityQuery<ESGunAttachmentComponent>();
    }

    protected virtual void OnEntInsertedIntoContainer(Entity<ESAttachableGunComponent> ent, ref EntInsertedIntoContainerMessage args)
    {
        var containerId = args.Container.ID;
        if (!ent.Comp.Slots.Any(s => s.ContainerId.Equals(containerId)))
            return;
        RefreshComponentAttachments(ent); // BF14-BLU
        _gun.RefreshModifiers(ent.Owner);
    }

    protected virtual void OnEntRemovedFromContainer(Entity<ESAttachableGunComponent> ent, ref EntRemovedFromContainerMessage args)
    {
        var containerId = args.Container.ID;
        if (!ent.Comp.Slots.Any(s => s.ContainerId.Equals(containerId)))
            return;
        RefreshComponentAttachments(ent); // BF14-BLU
        _gun.RefreshModifiers(ent.Owner);
    }

    // BF14-BLU: an attachment can temporarily override gun components. Preserve the originals and
    // select the last occupied slot for a component when more than one attachment provides it.
    private void RefreshComponentAttachments(Entity<ESAttachableGunComponent> ent)
    {
        if (!_netManager.IsServer)
        {
            _clientComponentGuns.Add(ent.Owner);
            return;
        }

        var desired = new Dictionary<string, (EntityUid Provider, EntityPrototype.ComponentRegistryEntry Entry)>();
        foreach (var attachment in EnumerateAttachments(ent))
        {
            if (!TryComp<ESGunComponentAttachmentComponent>(attachment, out var components))
                continue;

            foreach (var (name, entry) in components.Components)
                desired[name] = (attachment.Owner, entry);
        }

        foreach (var name in ent.Comp.ActiveComponentAttachments.Keys.Union(desired.Keys).ToArray())
        {
            var hadProvider = ent.Comp.ActiveComponentAttachments.TryGetValue(name, out var oldProvider);
            var hasProvider = desired.TryGetValue(name, out var next);
            if (hadProvider && hasProvider && oldProvider == next.Provider)
                continue;

            var componentType = _componentFactory.GetRegistration(name).Type;
            if (!hadProvider && EntityManager.TryGetComponent(ent.Owner, componentType, out var original))
            {
                var copy = _serializationManager.CreateCopy(original, notNullableOverride: true);
                ent.Comp.OriginalAttachmentComponents[name] = new EntityPrototype.ComponentRegistryEntry(copy);
            }

            if (hasProvider)
            {
                EntityManager.AddComponent(ent.Owner, _componentFactory.GetComponent(next.Entry), overwrite: true);
                ent.Comp.ActiveComponentAttachments[name] = next.Provider;
            }
            else
            {
                EntityManager.RemoveComponent(ent.Owner, componentType);
                if (ent.Comp.OriginalAttachmentComponents.Remove(name, out var originalEntry))
                    EntityManager.AddComponent(ent.Owner, _componentFactory.GetComponent(originalEntry));
                ent.Comp.ActiveComponentAttachments.Remove(name);
            }
        }
    }

    private void OnAttachableShutdown(Entity<ESAttachableGunComponent> ent, ref ComponentShutdown args)
    {
        if (!_netManager.IsServer)
        {
            if (!Terminating(ent.Owner) && _clientComponentStates.TryGetValue(ent.Owner, out var states))
            {
                foreach (var (name, state) in states)
                {
                    if (!_componentFactory.TryGetRegistration(name, out var registration) ||
                        !EntityManager.TryGetComponent(ent.Owner, registration.Type, out var current))
                        continue;

                    IComponent target = current;
                    _serializationManager.CopyTo(state.Original, ref target, notNullableOverride: true);
                }
            }
            _clientComponentGuns.Remove(ent.Owner);
            _clientComponentStates.Remove(ent.Owner);
            return;
        }

        if (Terminating(ent.Owner))
            return;

        foreach (var name in ent.Comp.ActiveComponentAttachments.Keys.ToArray())
        {
            EntityManager.RemoveComponent(ent.Owner, _componentFactory.GetRegistration(name).Type);
            if (ent.Comp.OriginalAttachmentComponents.Remove(name, out var original))
                EntityManager.AddComponent(ent.Owner, _componentFactory.GetComponent(original));
        }

        ent.Comp.ActiveComponentAttachments.Clear();
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);
        if (_netManager.IsServer)
            return;

        foreach (var uid in _clientComponentGuns.ToArray())
        {
            if (!TryComp<ESAttachableGunComponent>(uid, out var attachable) || Terminating(uid))
            {
                _clientComponentGuns.Remove(uid);
                _clientComponentStates.Remove(uid);
                continue;
            }

            RefreshClientComponentAttachments((uid, attachable));
        }
    }

    // Server-added components can contain non-networked prototype settings. The client already has
    // the attachment prototype, so apply those settings after the server's entity state is processed.
    private void RefreshClientComponentAttachments(Entity<ESAttachableGunComponent> ent)
    {
        var desired = new Dictionary<string, (EntityUid Provider, EntityPrototype.ComponentRegistryEntry Entry)>();
        foreach (var attachment in EnumerateAttachments(ent))
        {
            if (!TryComp<ESGunComponentAttachmentComponent>(attachment, out var components))
                continue;

            foreach (var (name, entry) in components.Components)
                desired[name] = (attachment.Owner, entry);
        }

        if (!_clientComponentStates.TryGetValue(ent.Owner, out var active))
        {
            active = new Dictionary<string, ClientComponentAttachment>();
            _clientComponentStates.Add(ent.Owner, active);
        }

        foreach (var name in active.Keys.Union(desired.Keys).ToArray())
        {
            var hadProvider = active.TryGetValue(name, out var previous);
            var hasProvider = desired.TryGetValue(name, out var next);
            if (!_componentFactory.TryGetRegistration(name, out var registration))
                continue;

            EntityManager.TryGetComponent(ent.Owner, registration.Type, out var current);
            if (!hasProvider)
            {
                if (hadProvider && current != null)
                {
                    IComponent target = current;
                    _serializationManager.CopyTo(previous!.Original, ref target, notNullableOverride: true);
                }
                active.Remove(name);
                continue;
            }

            // Wait for the authoritative component to arrive. Some components are server-only.
            if (current == null)
                continue;
            if (hadProvider && previous!.Provider == next.Provider && ReferenceEquals(previous.Component, current))
                continue;

            IComponent targetComponent = current;
            var original = hadProvider ? previous!.Original : _serializationManager.CreateCopy(targetComponent, notNullableOverride: true);
            _serializationManager.CopyTo(next.Entry.Component, ref targetComponent, notNullableOverride: true);
            active[name] = new ClientComponentAttachment(next.Provider, targetComponent, original);
        }

        if (desired.Count == 0 && active.Count == 0)
        {
            _clientComponentGuns.Remove(ent.Owner);
            _clientComponentStates.Remove(ent.Owner);
        }
    }

    private void OnGunRefreshModifiers(Entity<ESAttachableGunComponent> ent, ref GunRefreshModifiersEvent args)
    {
        foreach (var attachment in EnumerateAttachments(ent))
        {
            RaiseLocalEvent(attachment, ref args);
        }
    }

    // BF14-BLU: relay the wield bonus separately so attachments do not multiply the gun's base spread twice.
    private void OnGunWieldModifiers(Entity<ESAttachableGunComponent> ent, ref ESGunWieldModifiersEvent args)
    {
        foreach (var attachment in EnumerateAttachments(ent))
            RaiseLocalEvent(attachment, ref args);
    }

    private void OnAfterInteract(Entity<ESAttachableGunComponent> ent, ref InteractUsingEvent args)
    {
        if (args.Handled)
            return;

        if (!TryFindEmptyValidSlot(ent.AsNullable(), args.Used, out var slot))
            return;
        args.Handled = TryInsertAttachment(ent.AsNullable(), args.Used, slot.Value);
    }

    private void OnExamined(Entity<ESAttachableGunComponent> ent, ref ExaminedEvent args)
    {
        var attachments = EnumerateAttachments(ent).ToList();
        if (attachments.Count == 0)
            return;

        var attachmentString = ContentLocalizationManager.FormatList(attachments.Select(e => Name(e)).ToList());
        args.PushMarkup(Loc.GetString("es-gun-attachment-examine-text", ("attachments", attachmentString)));
    }

    private void OnAttachableGunModifySlots(ESAttachableGunModifySlotEvent msg, EntitySessionEventArgs args)
    {
        if (args.SenderSession.AttachedEntity is not { } user ||
            !TryGetEntity(msg.Gun, out var gunUid) ||
            !TryComp<ESAttachableGunComponent>(gunUid, out var gunComp) ||
            !gunComp.Slots.TryGetValue(msg.SlotIndex, out var slot))
            return;

        if (!_actionBlocker.CanInteract(user, gunUid))
            return;

        if (TryGetAttachment((gunUid.Value, gunComp), slot, out var attachment))
        {
            _container.Remove(attachment.Value.Owner, _container.GetContainer(gunUid.Value, slot.ContainerId));
            _hands.TryPickupAnyHand(user, attachment.Value);
        }
        else if (_hands.TryGetActiveItem(user, out var held))
        {
            TryInsertAttachment((gunUid.Value, gunComp), held.Value, slot);
        }
    }

    private void OnGunSoundRefreshModifiers(Entity<ESGunSoundAttachmentComponent> ent, ref GunRefreshModifiersEvent args)
    {
        args.SoundGunshot = ent.Comp.Sound;
    }

    // BF14-BLU: restore Battlefield14 attachment recoil and spread modifiers.
    private void OnGunRecoilRefreshModifiers(Entity<ESGunRecoilAttachmentComponent> ent, ref GunRefreshModifiersEvent args)
    {
        args.AngleDecay *= ent.Comp.RecoilRecoveryModifier;
        args.AngleIncrease *= ent.Comp.RecoilIncreaseModifier;
        args.MinAngle *= ent.Comp.MinSpreadModifier;
        args.MaxAngle *= ent.Comp.MaxSpreadModifier;
    }

    private void OnGunWieldRecoilModifiers(Entity<ESGunWieldRecoilAttachmentComponent> ent, ref ESGunWieldModifiersEvent args)
    {
        args.AngleDecay *= ent.Comp.WieldRecoilRecoveryModifier;
        args.AngleIncrease *= ent.Comp.WieldRecoilIncreaseModifier;
        args.MinAngle *= ent.Comp.WieldMinSpreadModifier;
        args.MaxAngle *= ent.Comp.WieldMaxSpreadModifier;
    }

    // BF14-BLU: show the source attachment modifiers in the examining player's language.
    private void OnRecoilAttachmentExamined(Entity<ESGunRecoilAttachmentComponent> ent, ref ExaminedEvent args)
    {
        AddModifierExamine(ref args, "es-gun-attachments-inspect-modifier-recovery", ent.Comp.RecoilRecoveryModifier, true);
        AddModifierExamine(ref args, "es-gun-attachments-inspect-modifier-recoil", ent.Comp.RecoilIncreaseModifier, false);
        AddModifierExamine(ref args, "es-gun-attachments-inspect-modifier-minspread", ent.Comp.MinSpreadModifier, false);
        AddModifierExamine(ref args, "es-gun-attachments-inspect-modifier-maxspread", ent.Comp.MaxSpreadModifier, false);
    }

    private void OnWieldRecoilAttachmentExamined(Entity<ESGunWieldRecoilAttachmentComponent> ent, ref ExaminedEvent args)
    {
        AddModifierExamine(ref args, "es-gun-attachments-inspect-modifier-recovery-wield", ent.Comp.WieldRecoilRecoveryModifier, false);
        AddModifierExamine(ref args, "es-gun-attachments-inspect-modifier-recoil-wield", ent.Comp.WieldRecoilIncreaseModifier, true);
        AddModifierExamine(ref args, "es-gun-attachments-inspect-modifier-minspread-wield", ent.Comp.WieldMinSpreadModifier, true);
        AddModifierExamine(ref args, "es-gun-attachments-inspect-modifier-maxspread-wield", ent.Comp.WieldMaxSpreadModifier, true);
    }

    private void AddModifierExamine(ref ExaminedEvent args, string key, float modifier, bool higherIsBetter)
    {
        var color = modifier == 1f ? Color.Gold : (modifier > 1f) == higherIsBetter ? Color.Lime : Color.Crimson;
        args.PushMarkup(Loc.GetString(key, ("color", color), ("modifier", modifier)));
    }

    public bool HasAttachment(Entity<ESAttachableGunComponent> ent, ESGunAttachmentSlot slot)
    {
        return TryGetAttachment(ent, slot, out _);
    }

    public bool TryGetAttachment(Entity<ESAttachableGunComponent> ent, ESGunAttachmentSlot slot, [NotNullWhen(true)] out Entity<ESGunAttachmentComponent>? attachment)
    {
        attachment = null;
        if (!_container.TryGetContainer(ent, slot.ContainerId, out var container))
            return false;

        foreach (var contained in container.ContainedEntities)
        {
            if (!IsAttachmentValid(contained, slot))
                continue;
            attachment = (contained, _attachmentQuery.Get(contained));
            return true;
        }
        return false;
    }

    public bool IsAttachmentValid(Entity<ESGunAttachmentComponent?> ent, ESGunAttachmentSlot slot)
    {
        if (!_attachmentQuery.Resolve(ent, ref ent.Comp))
            return false;

        return _entityWhitelist.IsWhitelistPass(slot.Whitelist, ent);
    }

    public bool TryFindEmptyValidSlot(Entity<ESAttachableGunComponent?> gun,
        Entity<ESGunAttachmentComponent?> attachment,
        [NotNullWhen(true)] out ESGunAttachmentSlot? outSlot)
    {
        outSlot = null;
        if (!Resolve(gun, ref gun.Comp) ||
            !Resolve(attachment, ref attachment.Comp, false))
            return false;

        foreach (var slot in gun.Comp.Slots)
        {
            // Slot is filled, can't be used.
            if (HasAttachment((gun, gun.Comp), slot))
                continue;

            if (!IsAttachmentValid(attachment, slot))
                continue;
            outSlot = slot;
            break;
        }

        return outSlot != null;
    }

    public bool TryInsertAttachment(Entity<ESAttachableGunComponent?> gun, Entity<ESGunAttachmentComponent?> attachment, ESGunAttachmentSlot slot)
    {
        if (!Resolve(gun, ref gun.Comp) ||
            !Resolve(attachment, ref attachment.Comp, false))
            return false;

        if (HasAttachment((gun, gun.Comp), slot) || !IsAttachmentValid(attachment, slot))
            return false;

        InsertAttachment(gun, attachment, slot);
        return true;
    }

    public void InsertAttachment(Entity<ESAttachableGunComponent?> gun, Entity<ESGunAttachmentComponent?> attachment, ESGunAttachmentSlot slot)
    {
        if (!Resolve(gun, ref gun.Comp) ||
            !Resolve(attachment, ref attachment.Comp))
            return;

        var container = _container.EnsureContainer<ContainerSlot>(gun, slot.ContainerId) /* BF14-BLU: GetContainer -> EnsureContainer, so a gun needn't declare its attachment slots twice */;
        _container.Insert(attachment.Owner, container);
    }

    public IEnumerable<Entity<ESGunAttachmentComponent>> EnumerateAttachments(Entity<ESAttachableGunComponent> ent)
    {
        foreach (var slot in ent.Comp.Slots)
        {
            if (TryGetAttachment(ent, slot, out var attachment))
                yield return attachment.Value;
        }
    }
}
