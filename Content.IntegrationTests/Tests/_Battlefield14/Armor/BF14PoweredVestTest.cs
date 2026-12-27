using Content.IntegrationTests.Fixtures;
using Content.Shared.Damage;
using Content.Shared.Damage.Prototypes;
using Content.Shared.Damage.Systems;
using Content.Shared.FixedPoint;
using Content.Shared.Inventory;
using Content.Shared.Item.ItemToggle;
using Content.Shared.Power.EntitySystems;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests._Battlefield14.Armor;

[TestFixture]
public sealed class BF14PoweredVestTest : GameTest
{
    public override PoolSettings PoolSettings => PsDisconnected;

    [Test]
    public async Task ShieldProtectsWearerAndRequiresFullRecharge()
    {
        var map = await Pair.CreateTestMap();
        await Server.WaitAssertion(() =>
        {
            var coordinates = new MapCoordinates(0, 0, map.MapId);
            var wearer = SEntMan.SpawnEntity("MobHuman", coordinates);
            var vest = SEntMan.SpawnEntity("BF14ClothingOuterArmorPCVRecharging", coordinates);
            var inventory = SEntMan.System<InventorySystem>();
            var toggle = SEntMan.System<ItemToggleSystem>();
            var battery = SEntMan.System<SharedBatterySystem>();
            var damage = SEntMan.System<DamageableSystem>();

            Assert.That(inventory.TryEquip(wearer, vest, "outerClothing", silent: true, force: true));
            var shot = new DamageSpecifier();
            shot.DamageDict.Add((ProtoId<DamageTypePrototype>) "Piercing", FixedPoint2.New(10));
            damage.TryChangeDamage(vest, shot);
            Assert.That(battery.GetCharge(vest), Is.EqualTo(20f));
            Assert.That(toggle.TryActivate(vest, wearer, predicted: false));

            damage.TryChangeDamage(wearer, shot, out var dealt);
            Assert.That(dealt.GetTotal(), Is.EqualTo(FixedPoint2.Zero));
            Assert.That(battery.GetCharge(vest), Is.LessThan(20f));

            var chargeAfterShot = battery.GetCharge(vest);
            var shock = new DamageSpecifier();
            shock.DamageDict.Add((ProtoId<DamageTypePrototype>) "Shock", FixedPoint2.New(10));
            damage.TryChangeDamage(wearer, shock);
            Assert.That(battery.GetCharge(vest), Is.EqualTo(chargeAfterShot));

            battery.SetCharge(vest, 0);
            Assert.That(toggle.IsActivated(vest), Is.False);
            battery.SetCharge(vest, 10);
            Assert.That(toggle.TryActivate(vest, wearer, predicted: false), Is.False);
            battery.SetCharge(vest, 20);
            Assert.That(toggle.TryActivate(vest, wearer, predicted: false));

            Assert.That(inventory.TryUnequip(wearer, "outerClothing", force: true));
            damage.TryChangeDamage(wearer, shot, out var unprotected);
            Assert.That(unprotected.GetTotal(), Is.GreaterThan(FixedPoint2.Zero));
        });
    }
}
