using System.Linq;
using Content.IntegrationTests.Fixtures;
using Content.Server._KS14.Battlefield14.Conquest;
using Content.Server.GameTicking;
using Content.Server.GameTicking.Presets;
using Content.Server.Maps;
using Content.Server.Station.Components;
using Content.Server.Station.Systems;
using Content.Shared._KS14.ZLevel;
using Content.Shared.Maps;
using Content.Shared.Station.Components;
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
    public async Task TurbineCavesLoadWithRock()
    {
        await Server.WaitAssertion(() =>
        {
            var loader = SEntMan.System<MapLoaderSystem>();
            var options = DeserializationOptions.Default with { InitializeMaps = true };
            Assert.That(loader.TryLoadMap(new ResPath("/Maps/_Battlefield14/Planets/caves.yml"), out var map, out _, options), Is.True);
            Assert.That(SEntMan.EntityQuery<MetaDataComponent>().Any(meta => meta.EntityPrototype?.ID.StartsWith("WallRock") == true), Is.True);
            SEntMan.DeleteEntity(map!.Value.Owner);
        });
    }

    [Test]
    public async Task TurbineMapLoadsWithHillAndTeamSpawns()
    {
        await Server.WaitAssertion(() =>
        {
            var options = DeserializationOptions.Default with { InitializeMaps = true };
            var ticker = SEntMan.System<GameTicker>();
            var grids = ticker.LoadGameMap(SProtoMan.Index<GameMapPrototype>("BF14TurbineKOTH"), out var mapId, options);
            Assert.That(grids, Is.Not.Empty);
            var station = grids.Select(grid => SEntMan.System<StationSystem>().GetOwningStation(grid)).FirstOrDefault(uid => uid != null);
            Assert.That(station, Is.Not.Null, "the mapped grid should become the configured objective station");
            Assert.That(SComp<BF14ConquestManagerComponent>(station!.Value).MaxTickets, Is.EqualTo(300));
            var jobs = SComp<StationJobsComponent>(station.Value).SetupAvailableJobs;
            foreach (var job in new[] { "TDMBlue", "TDMBluePointman", "TDMBlueMarksman", "TDMRed", "TDMRedPointman", "TDMRedMarksman" })
                Assert.That(jobs.Keys.Any(key => key.Id == job), Is.True, job);
            Assert.That(SComp<StationDataComponent>(station.Value).Grids, Does.Contain(grids[0]));

            var preset = SProtoMan.Index<GamePresetPrototype>("BF14_TDMObjective");
            Assert.That(preset.MapPool?.Id, Is.EqualTo("BF14MapPoolTDMObjective"));
            Assert.That(SProtoMan.Index<GameMapPoolPrototype>(preset.MapPool!.Value).Maps.Any(id => id.Id == "BF14TurbineKOTH"), Is.True);
            var prototypes = SEntMan.EntityQuery<MetaDataComponent>().Select(meta => meta.EntityPrototype?.ID).ToHashSet();
            foreach (var id in new[] { "BF14CapturePointDeathmatchKOTH", "BF14BlueTeamFlag", "BF14RedTeamFlag", "SpawnPointTDMBlue", "SpawnPointTDMRed", "ComputerTabletopFrame" })
                Assert.That(prototypes, Does.Contain(id), id);
            var mapUid = SEntMan.System<SharedMapSystem>().GetMapOrInvalid(mapId);
            Assert.That(SEntMan.System<KsZLevelSystem>().TryGetZLevelBelow(mapUid, out var caves), Is.True, "the caves should load under Turbine");
            Assert.That(caves, Is.Not.Null);
            SEntMan.DeleteEntity(station.Value);
            SEntMan.DeleteEntity(caves!.Value.Owner);
            SEntMan.DeleteEntity(mapUid);
        });
    }
}
