using Content.IntegrationTests.Fixtures;
using Content.Shared.Physics;
using Robust.Shared.GameObjects;
using Robust.Shared.Physics;

namespace Content.IntegrationTests.Tests._Battlefield14.Conquest;

[TestFixture]
public sealed class BF14FogWallTest : GameTest
{
    public override PoolSettings PoolSettings => PsDisconnected;

    [TestPrototypes]
    private const string Prototypes = @"
- type: entity
  id: BF14TestFogWall
  parent: BF14FogWallBlitz
  components:
  - type: TimedDespawn
    lifetime: 0.1
";

    [Test]
    public async Task FogBlocksAndThenClears()
    {
        var map = await Pair.CreateTestMap();
        EntityUid fog = default;
        await Server.WaitAssertion(() =>
        {
            fog = SSpawnAtPosition("BF14TestFogWall", map.GridCoords);
            var fixture = SComp<FixturesComponent>(fog).Fixtures["fix1"];
            Assert.That(fixture.CollisionLayer & (int) CollisionGroup.Impassable, Is.Not.Zero);
            Assert.That(SEntMan.HasComponent<OccluderComponent>(fog), Is.True);
        });

        await Pair.RunTicksSync(15);
        await Server.WaitAssertion(() => Assert.That(SEntMan.Deleted(fog), Is.True));
    }
}
