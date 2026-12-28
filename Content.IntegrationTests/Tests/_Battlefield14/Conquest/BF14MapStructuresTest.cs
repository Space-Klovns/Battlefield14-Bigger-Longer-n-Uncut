using System.Linq;
using Content.IntegrationTests.Fixtures;
using Content.Server.Power.Components;
using Content.Shared.Chemistry.EntitySystems;
using Content.Shared.Climbing.Components;
using Content.Shared.Damage;
using Content.Shared.Damage.Prototypes;
using Content.Shared.Damage.Systems;
using Content.Shared.Doors.Components;
using Content.Shared.Doors.Systems;
using Content.Shared.FixedPoint;
using Content.Shared.Movement.Components;
using Content.Shared.Physics;
using Content.Shared.Power.EntitySystems;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Physics;
using Robust.Shared.Physics.Components;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests._Battlefield14.Conquest;

[TestFixture]
public sealed class BF14MapStructuresTest : GameTest
{
    public override PoolSettings PoolSettings => PsDisconnected;

    [Test]
    public async Task GracePeriodSpawnerAdvancesAndCleansUp()
    {
        var map = await Pair.CreateTestMap();
        EntityUid initial = default;
        await Server.WaitPost(() => initial = SEntMan.SpawnEntity("GracePeriodAnnouncerSpawnerTDM30Sec", map.GridCoords));

        await Pair.RunTicksSync((int) (2 * Server.Timing.TickRate));
        await Server.WaitAssertion(() =>
        {
            Assert.That(SEntMan.EntityExists(initial), Is.False);
            Assert.That(SEntMan.EntityQuery<MetaDataComponent>().Any(meta => meta.EntityPrototype?.ID == "GracePeriodAnnouncerSpawnerTDMActive"), Is.True);
        });

        await Pair.RunTicksSync((int) (29 * Server.Timing.TickRate));
        await Server.WaitAssertion(() =>
        {
            Assert.That(SEntMan.EntityQuery<MetaDataComponent>().Any(meta => meta.EntityPrototype?.ID == "GracePeriodAnnouncerSpawnerTDMActive"), Is.False);
            Assert.That(SEntMan.EntityQuery<MetaDataComponent>().Any(meta => meta.EntityPrototype?.ID == "BaseGracePeriodAnnouncerTDM"), Is.True);
        });

        await Pair.RunTicksSync((int) (7 * Server.Timing.TickRate));
        await Server.WaitAssertion(() =>
            Assert.That(SEntMan.EntityQuery<MetaDataComponent>().Any(meta => meta.EntityPrototype?.ID == "BaseGracePeriodAnnouncerTDM"), Is.False));
    }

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

            foreach (var id in new[] { "SmallLightDim", "BlastDoorExteriorIndestructibleOpen", "SignNfsdArmoury", "GunneryServerBase" })
                Assert.That(SEntMan.EntityExists(SEntMan.SpawnEntity(id, map.GridCoords)), Is.True, id);
        });
    }

    [Test]
    public async Task DoubleAirlocksOpenAcrossTheirTwoTileFixtures()
    {
        var map = await Pair.CreateTestMap();
        EntityUid solid = default, glass = default;
        await Server.WaitAssertion(() =>
        {
            solid = SEntMan.SpawnEntity("AirlockDouble", new EntityCoordinates(map.Grid, 0, 0));
            glass = SEntMan.SpawnEntity("AirlockDoubleGlass", new EntityCoordinates(map.Grid, 4, 0));
            foreach (var door in new[] { solid, glass })
            {
                var shape = SComp<FixturesComponent>(door).Fixtures["fix1"].Shape;
                var bounds = shape.ComputeAABB(Robust.Shared.Physics.Transform.Empty, 0);
                Assert.That(bounds.Width, Is.EqualTo(1.98f).Within(0.05f));
                SEntMan.System<SharedDoorSystem>().StartOpening(door, playSounds: false);
            }
            Assert.That(SComp<OccluderComponent>(solid).LocalBounds.Width, Is.EqualTo(2f).Within(0.001f));
            Assert.That(SComp<OccluderComponent>(glass).Enabled, Is.False);
        });

        await Pair.RunTicksSync(120);
        await Server.WaitAssertion(() =>
        {
            foreach (var door in new[] { solid, glass })
            {
                Assert.That(SComp<DoorComponent>(door).State, Is.EqualTo(DoorState.Open));
                Assert.That(SComp<PhysicsComponent>(door).CanCollide, Is.False);
            }
        });
    }
}
