using Content.Shared.Damage;
using Content.Shared.Damage.Systems;
using Content.Shared.Inventory.Events;
using Content.Shared.Item.ItemToggle;
using Content.Shared.Item.ItemToggle.Components;
using Content.Shared.Power;
using Content.Shared.Power.Components;
using Content.Shared.Power.EntitySystems;

namespace Content.Server._KS14.Battlefield14.PoweredVest;

/// <summary>Applies a worn vest's shield before its regular armour and spends shield charge on absorbed hits.</summary>
public sealed class BF14PoweredVestSystem : EntitySystem
{
    [Dependency] private readonly DamageableSystem _damageable = default!;
    [Dependency] private readonly SharedBatterySystem _battery = default!;
    [Dependency] private readonly ItemToggleSystem _toggle = default!;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<BF14PoweredVestComponent, GotEquippedEvent>(OnEquipped);
        SubscribeLocalEvent<BF14PoweredVestComponent, GotUnequippedEvent>(OnUnequipped);
        SubscribeLocalEvent<BF14PoweredVestComponent, DamageDealtEvent>(OnShieldDamage);
        SubscribeLocalEvent<BF14PoweredVestComponent, ItemToggleActivateAttemptEvent>(OnActivateAttempt);
        SubscribeLocalEvent<BF14PoweredVestComponent, ChargeChangedEvent>(OnChargeChanged);
        SubscribeLocalEvent<BF14PoweredVestComponent, BatteryStateChangedEvent>(OnBatteryStateChanged);
        SubscribeLocalEvent<BF14PoweredVestWearerComponent, DamageModifyEvent>(OnWearerDamage);
    }

    private void OnEquipped(EntityUid uid, BF14PoweredVestComponent component, GotEquippedEvent args)
    {
        EnsureComp<BF14PoweredVestWearerComponent>(args.EquipTarget).Vest = uid;
    }

    private void OnUnequipped(EntityUid uid, BF14PoweredVestComponent component, GotUnequippedEvent args)
    {
        if (TryComp<BF14PoweredVestWearerComponent>(args.EquipTarget, out var wearer) && wearer.Vest == uid)
            RemComp<BF14PoweredVestWearerComponent>(args.EquipTarget);
    }

    private void OnWearerDamage(EntityUid uid, BF14PoweredVestWearerComponent wearer, DamageModifyEvent args)
    {
        if (wearer.Vest is not { } vest || !TryComp<BF14PoweredVestComponent>(vest, out var shield) ||
            !TryComp<ItemToggleComponent>(vest, out var toggle) || !toggle.Activated || args.Damage.GetTotal() <= 0)
            return;

        if (!args.KsPreviewOnly)
            _damageable.TryChangeDamage(vest, DamageSpecifier.ApplyModifierSet(args.OriginalDamage, shield.ShieldModifier));

        args.Damage = DamageSpecifier.ApplyModifierSet(args.Damage, shield.WearerModifier);
    }

    private void OnActivateAttempt(EntityUid uid, BF14PoweredVestComponent component, ref ItemToggleActivateAttemptEvent args)
    {
        if (component.Discharged || !TryComp<BatteryComponent>(uid, out var battery) || _battery.GetCharge((uid, battery)) < 1f)
            args.Cancelled = true;
    }

    private void OnShieldDamage(EntityUid uid, BF14PoweredVestComponent component, ref DamageDealtEvent args)
    {
        if (!TryComp<ItemToggleComponent>(uid, out var toggle) || !toggle.Activated)
            return;

        var amount = 0f;
        foreach (var (type, value) in args.Damage.DamageDict)
        {
            if (component.WearerModifier.Coefficients.ContainsKey(type))
                amount += value.Float();
        }
        if (amount > 0f)
            _battery.UseCharge(uid, amount);
    }

    private void OnChargeChanged(EntityUid uid, BF14PoweredVestComponent component, ref ChargeChangedEvent args)
    {
        if (component.Discharged || args.CurrentCharge >= 1f)
            return;

        component.Discharged = true;
        SetRechargeRate(uid, component.DischargedRechargeRate);
        _toggle.TryDeactivate(uid, predicted: false);
    }

    private void OnBatteryStateChanged(EntityUid uid, BF14PoweredVestComponent component, ref BatteryStateChangedEvent args)
    {
        if (!component.Discharged || args.NewState != BatteryState.Full)
            return;

        component.Discharged = false;
        SetRechargeRate(uid, component.ChargedRechargeRate);
    }

    private void SetRechargeRate(EntityUid uid, float rate)
    {
        if (!TryComp<BatterySelfRechargerComponent>(uid, out var recharger))
            return;

        recharger.AutoRechargeRate = rate;
        Dirty(uid, recharger);
        _battery.RefreshChargeRate(uid);
    }
}
