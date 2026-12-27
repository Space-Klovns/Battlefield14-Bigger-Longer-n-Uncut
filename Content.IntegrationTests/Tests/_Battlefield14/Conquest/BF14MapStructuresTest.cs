using System.Linq;
using Content.IntegrationTests.Fixtures;
using Content.Server.Power.Components;
using Content.Shared.Climbing.Components;
using Content.Shared.Physics;
using Content.Shared.Power.EntitySystems;
using Robust.Shared.GameObjects;
using Robust.Shared.Physics;

namespace Content.IntegrationTests.Tests._Battlefield14.Conquest;

[TestFixture]
public sealed class BF14MapStructuresTest : GameTest
{
    public override PoolSettings PoolSettings => PsDisconnected;

    [Test]
    public async Task PlatformsAndFuseboxSpawnWithSourceSettings()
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
        });
    }
}
