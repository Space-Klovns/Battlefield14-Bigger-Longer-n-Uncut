using System.Linq;
using Content.IntegrationTests.Fixtures;
using Content.Server.Spawners.Components;
using Content.Shared._KS14.Language;
using Content.Shared._KS14.Language.Components;
using Content.Shared._KS14.Station;
using Content.Shared.NPC.Components;
using Content.Shared.NPC.Prototypes;
using Content.Shared.Roles;
using Content.Shared.Station;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests._Battlefield14.Conquest;

[TestFixture]
public sealed class BF14TeamLoadoutTest : GameTest
{
    public override PoolSettings PoolSettings => PsDisconnected;

    [Test]
    public async Task TeamJobsEquipTheirGearAndFaction()
    {
        var map = await Pair.CreateTestMap();
        await Server.WaitAssertion(() =>
        {
            var coordinates = new MapCoordinates(0, 0, map.MapId);
            var spawning = SEntMan.System<SharedStationSpawningSystem>();
            var jobs = new[] { "TDMBlue", "TDMBluePointman", "TDMBlueMarksman", "TDMRed", "TDMRedPointman", "TDMRedMarksman" };
            foreach (var id in jobs)
            {
                var job = Server.ProtoMan.Index<JobPrototype>(id);
                var wearer = SEntMan.SpawnEntity("MobHuman", coordinates);
                var gear = Server.ProtoMan.Index(job.StartingGear!.Value);
                var placement = new KsGearPlacement();
                spawning.EquipStartingGear(wearer, (IEquipmentLoadout) gear, placement: placement);
                Assert.That(placement.Missing, Is.Empty, $"{id} refers to missing slots");
                Assert.That(placement.Unplaced, Is.Empty,
                    $"{id} could not place: {string.Join(", ", placement.Unplaced.Select(ent => SComp<MetaDataComponent>(ent).EntityPrototype?.ID))}");

                foreach (var special in job.Special)
                    special.AfterEquip(wearer);

                var blue = id.StartsWith("TDMBlue");
                var faction = new ProtoId<NpcFactionPrototype>(blue ? "BF14USMC" : "BF14VDV");
                var language = new ProtoId<KsLanguagePrototype>(blue ? "BF14LangBlue" : "BF14LangRed");
                Assert.That(SComp<NpcFactionMemberComponent>(wearer).Factions, Does.Contain(faction), id);
                Assert.That(SComp<KsLanguageSpeakerComponent>(wearer).Spoken, Does.Contain(language), id);

                var marker = SEntMan.SpawnEntity("SpawnPoint" + id, coordinates);
                Assert.That(SComp<SpawnPointComponent>(marker).Job, Is.EqualTo(new ProtoId<JobPrototype>(id)));
            }
        });
    }
}
