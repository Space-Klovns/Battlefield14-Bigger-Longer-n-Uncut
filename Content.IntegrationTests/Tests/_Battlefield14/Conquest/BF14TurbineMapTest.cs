using System.Linq;
using Content.IntegrationTests.Fixtures;
using Robust.Shared.EntitySerialization;
using Robust.Shared.EntitySerialization.Systems;
using Robust.Shared.GameObjects;
using Robust.Shared.Utility;

namespace Content.IntegrationTests.Tests._Battlefield14.Conquest;

[TestFixture]
public sealed class BF14TurbineMapTest : GameTest
{
    public override PoolSettings PoolSettings => PsDisconnected;

    [Test]
    public async Task TurbineMapLoadsWithHillAndTeamSpawns()
    {
        await Server.WaitAssertion(() =>
        {
            var loader = SEntMan.System<MapLoaderSystem>();
            var options = DeserializationOptions.Default with { InitializeMaps = true };
            Assert.That(loader.TryLoadMap(new ResPath("/Maps/_Battlefield14/Deathmatch/turbineKOTH.yml"), out var map, out var grids, options), Is.True);
            Assert.That(grids, Is.Not.Empty);
            var prototypes = SEntMan.EntityQuery<MetaDataComponent>().Select(meta => meta.EntityPrototype?.ID).ToHashSet();
            foreach (var id in new[] { "BF14CapturePointDeathmatchKOTH", "BF14BlueTeamFlag", "BF14RedTeamFlag", "SpawnPointTDMBlue", "SpawnPointTDMRed", "ComputerTabletopFrame" })
                Assert.That(prototypes, Does.Contain(id), id);
            SEntMan.DeleteEntity(map!.Value.Owner);
        });
    }
}
