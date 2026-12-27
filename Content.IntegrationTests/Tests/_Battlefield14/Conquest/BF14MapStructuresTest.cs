using System.Linq;
using Content.IntegrationTests.Fixtures;
using Content.Server.Power.Components;
using Content.Shared.Chemistry.EntitySystems;
using Content.Shared.Climbing.Components;
using Content.Shared.Damage;
using Content.Shared.Damage.Prototypes;
using Content.Shared.Damage.Systems;
using Content.Shared.FixedPoint;
using Content.Shared.Movement.Components;
using Content.Shared.Physics;
using Content.Shared.Power.EntitySystems;
using Robust.Shared.GameObjects;
using Robust.Shared.Physics;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests._Battlefield14.Conquest;

[TestFixture]
public sealed class BF14MapStructuresTest : GameTest
{
    public override PoolSettings PoolSettings => PsDisconnected;

    [Test]
    public async Task MapStructuresSpawnWithSourceSettings()
    {
        var map = await Pair.CreateTestMap();
        await Server.WaitAssertion(() =>
        {
            foreach (var (id, count) in new[]
                     {
                         ("CMPlatform", 1), ("CMPlatformCorner", 2), ("RMCPlatformCornerSmall", 1),
                         ("RMCPlatformStairLeft", 1), ("RMCPlatformStairRight", 1),
                     })
            {
                var platform = SEntMan.SpawnEntity(id, map.GridCoords);
                var fixtures = SComp<FixturesComponent>(platform).Fixtures;
                Assert.That(fixtures.Count, Is.EqualTo(count), id);
                Assert.That(fixtures.Values.All(f => (f.CollisionLayer & (int) CollisionGroup.TableLayer) != 0), Is.True, id);
                Assert.That(SComp<ClimbableComponent>(platform).ClimbDelay, Is.EqualTo(0.25f), id);
            }

            var fusebox = SEntMan.SpawnEntity("BF14Fusebox", map.GridCoords);
            Assert.That(SEntMan.System<SharedBatterySystem>().GetCharge(fusebox), Is.EqualTo(50000000f));
            Assert.That(SComp<PowerNetworkBatteryComponent>(fusebox).MaxSupply, Is.EqualTo(15000f));

            var water = SEntMan.SpawnEntity("N14FloorWaterDirtyEntity", map.GridCoords);
            Assert.That(SComp<SpeedModifierContactsComponent>(water).WalkSpeedModifier, Is.EqualTo(0.5f));
            Assert.That(SEntMan.System<SharedSolutionContainerSystem>().TryGetSolution(water, "pool", out _, out _));

            var door = SEntMan.SpawnEntity("BlastDoorIndestructible", map.GridCoords);
            var hit = new DamageSpecifier();
            hit.DamageDict.Add((ProtoId<DamageTypePrototype>) "Blunt", FixedPoint2.New(100));
            SEntMan.System<DamageableSystem>().TryChangeDamage(door, hit, out var dealt);
            Assert.That(dealt.GetTotal(), Is.EqualTo(FixedPoint2.Zero));

            foreach (var id in new[]
                     {
                         "N14TableDeskMetalDirty", "N14TableDeskWoodSmall", "N14TableWoodSettler",
                         "N14ChairMetalRed", "N14ChairOfficeBlue", "N14Bed",
                     })
            {
                var furniture = SEntMan.SpawnEntity(id, map.GridCoords);
                Assert.That(SEntMan.HasComponent<FixturesComponent>(furniture), Is.True, id);
            }
        });
    }
}
