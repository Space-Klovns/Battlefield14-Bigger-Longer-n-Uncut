using System.Collections.Generic;
using System.Linq;
using Content.IntegrationTests.Fixtures;
using Content.Server.Spawners.Components;
using Content.Shared.Damage.Events;
using Content.Shared.FixedPoint;
using Content.Shared.Item;
using Content.Shared.Item.ItemToggle;
using Content.Shared.Kitchen.Components;
using Content.Shared.Weapons.Melee;
using Robust.Shared.GameObjects;

namespace Content.IntegrationTests.Tests._Battlefield14.Weapons;

[TestFixture]
public sealed class BF14MapLootTest : GameTest
{
    public override PoolSettings PoolSettings => PsDisconnected;

    [Test]
    public async Task RestoredMarkersSpawnTheirSelectedLoot()
    {
        var map = await Pair.CreateTestMap();
        await Server.WaitAssertion(() =>
        {
            foreach (var markerId in new[]
                     {
                         "RandomWeaponMapLowTierNATO", "RandomWeaponMapMidTierNATO", "RandomWeaponMapHighTierNATO",
                         "RandomAmmoMapLowTierNATO", "RandomAmmoMapMidTierNATO", "RandomAmmoMapHighTierNATO",
                         "RandomWeaponMapLowTierUS", "RandomWeaponMapMidTierUS", "RandomWeaponMapHighTierUS",
                         "RandomAmmoMapLowTierUS", "RandomAmmoMapMidTierUS", "RandomAmmoMapHighTierUS",
                         "RandomWeaponMapLowTierDE", "RandomWeaponMapMidTieDE", "RandomWeaponMapHighTierDE",
                         "RandomAmmoMapLowTierDE", "RandomAmmoMapMidTierDE", "RandomAmmoMapHighTierDE",
                         "RandomWeaponMapLowTierRU", "RandomWeaponMapMidTierRU", "RandomWeaponMapHighTierRU",
                         "RandomAmmoMapLowTierRU", "RandomAmmoMapMidTierRU", "RandomAmmoMapHighTierRU",
                         "RandomGearMapLowTierUNI", "RandomGearMapMidTierUNI", "RandomGearMapHighTierUNI",
                         "RandomClothingMapLowTierUNI", "RandomClothingMapMidTierUNI", "RandomClothingMapLowTierIndustrial",
                     })
            {
                var before = SEntMan.EntityQuery<MetaDataComponent>()
                    .Where(meta => meta.EntityPrototype != null)
                    .GroupBy(meta => meta.EntityPrototype!.ID)
                    .ToDictionary(group => group.Key, group => group.Count());
                var marker = SEntMan.SpawnEntity(markerId, map.GridCoords);
                var spawner = SComp<RandomSpawnerComponent>(marker);
                Assert.That(spawner.Chance, Is.EqualTo(1), markerId);
                Assert.That(spawner.Offset, Is.EqualTo(0.3f), markerId);
                var after = SEntMan.EntityQuery<MetaDataComponent>()
                    .Where(meta => meta.EntityPrototype != null)
                    .GroupBy(meta => meta.EntityPrototype!.ID)
                    .ToDictionary(group => group.Key, group => group.Count());
                Assert.That(spawner.Prototypes.Any(id => after.GetValueOrDefault(id.Id) > before.GetValueOrDefault(id.Id)), Is.True, markerId);
            }
        });
    }

    [Test]
    public async Task ArmorAppliesConfiguredStaminaResistance()
    {
        var map = await Pair.CreateTestMap();
        await Server.WaitAssertion(() =>
        {
            foreach (var (id, expected) in new[]
                     {
                         ("BF14ClothingOuterArmorPlateCarrierBlack", 80f),
                         ("BF14ClothingOuterArmorCivilian", 90f),
                         ("BF14ClothingOuterArmorPlateCarrierHeavy", 55f),
                         ("BF14ClothingOuterArmorBasicPlateCarrierEmpty", 90f),
                         ("BF14ClothingOuterArmorRU6B2Vest", 85f),
                         ("BF14ClothingOuterVoidsuitUSCombatMarine", 70f),
                         ("BF14ClothingOuterVoidsuitRussianCombatHeavy", 70f),
                     })
            {
                var armor = SEntMan.SpawnEntity(id, map.GridCoords);
                var damage = new BeforeStaminaDamageEvent(100f);
                SEntMan.EventBus.RaiseLocalEvent(armor, ref damage);
                Assert.That(damage.Value, Is.EqualTo(expected).Within(0.001f), id);
            }
        });
    }

    [Test]
    public async Task FoldingKnivesChangeDamageAndSizeWhenOpened()
    {
        var map = await Pair.CreateTestMap();
        await Server.WaitAssertion(() =>
        {
            foreach (var id in new[] { "BF14KnifeSwitchblade", "BF14KnifeFlipTacticool" })
            {
                var knife = SEntMan.SpawnEntity(id, map.GridCoords);
                var item = SComp<ItemComponent>(knife);
                var melee = SComp<MeleeWeaponComponent>(knife);
                var toggle = SEntMan.System<ItemToggleSystem>();
                Assert.That(item.Size.Id, Is.EqualTo("Small"), id);
                Assert.That(item.HeldPrefix, Is.EqualTo("off"), id);
                Assert.That(melee.Damage.DamageDict["Blunt"], Is.EqualTo(FixedPoint2.New(2)), id);
                Assert.That(SEntMan.HasComponent<SharpComponent>(knife), Is.False, id);
                Assert.That(toggle.TryActivate(knife, predicted: false), Is.True, id);
                Assert.That(item.Size.Id, Is.EqualTo("Normal"), id);
                Assert.That(item.HeldPrefix, Is.EqualTo("on"), id);
                Assert.That(melee.Damage.DamageDict["Slash"], Is.EqualTo(FixedPoint2.New(28)), id);
                Assert.That(SEntMan.HasComponent<SharpComponent>(knife), Is.True, id);
                Assert.That(toggle.TryDeactivate(knife, predicted: false), Is.True, id);
                Assert.That(item.Size.Id, Is.EqualTo("Small"), id);
                Assert.That(item.HeldPrefix, Is.EqualTo("off"), id);
                Assert.That(melee.Damage.DamageDict["Blunt"], Is.EqualTo(FixedPoint2.New(2)), id);
                Assert.That(SEntMan.HasComponent<SharpComponent>(knife), Is.False, id);
            }
        });
    }
}
