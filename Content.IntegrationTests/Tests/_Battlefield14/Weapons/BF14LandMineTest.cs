using Content.IntegrationTests.Fixtures;
using Content.Shared.StepTrigger.Systems;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;

namespace Content.IntegrationTests.Tests._Battlefield14.Weapons;

/// <summary>Battlefield14's placed mines must be armed as soon as they spawn.</summary>
[TestFixture]
public sealed class BF14LandMineTest : GameTest
{
    public override PoolSettings PoolSettings => PsDisconnected;

    [Test]
    public async Task PlacedMinesAllowStepTriggers()
    {
        var server = Pair.Server;
        var map = await Pair.CreateTestMap();
        await server.WaitAssertion(() =>
        {
            var origin = new EntityCoordinates(map.MapUid, 0, 0);
            foreach (var prototype in new[] { "BF14LandMinePFM1", "BF14LandMineTM62", "BF14LandMineM16A2APM" })
            {
                var mine = SSpawnAtPosition(prototype, origin);
                var attempt = new StepTriggerAttemptEvent { Source = mine, Tripper = mine };
                SEntMan.EventBus.RaiseLocalEvent(mine, ref attempt);
                Assert.That(attempt.Continue && !attempt.Cancelled, Is.True, $"{prototype} spawned unarmed");
            }
        });
    }
}
