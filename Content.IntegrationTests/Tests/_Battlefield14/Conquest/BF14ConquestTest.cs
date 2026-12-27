using Content.IntegrationTests.Fixtures;
using Content.Server._KS14.Battlefield14.Conquest;
using Content.Server.Station.Systems;
using Content.Shared._KS14.Battlefield14.Conquest;
using Content.Shared.Interaction;
using Content.Shared.Inventory;
using Content.Shared.NPC.Systems;
using Content.Shared.Station.Components;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;

namespace Content.IntegrationTests.Tests._Battlefield14.Conquest;

[TestFixture]
[TestOf(typeof(BF14ConquestSystem))]
public sealed class BF14ConquestTest : GameTest
{
    public override PoolSettings PoolSettings => PsDisconnected;

    [TestPrototypes]
    private const string Prototypes = @"
- type: entity
  id: BF14TestConquestPoint
  parent: BF14CapturePointDeathmatchKOTH
  components:
  - type: BF14ConquestPoint
    captureTime: 0.1
";

    [Test]
    public async Task UniformCapturesAndScoresForItsFaction()
    {
        var map = await Pair.CreateTestMap();
        EntityUid point = default, manager = default, station = default, wearer = default;
        await Server.WaitPost(() =>
        {
            var factions = SEntMan.System<NpcFactionSystem>();
            var usmc = "BF14USMC";
            var nato = "BF14NATO";
            var vdv = "BF14VDV";
            Assert.That(factions.IsFactionFriendly(usmc, nato), Is.True);
            Assert.That(factions.IsFactionHostile(usmc, vdv), Is.True);
            var coordinates = new MapCoordinates(0, 0, map.MapId);
            wearer = SEntMan.SpawnEntity("MobHuman", coordinates);
            var uniform = SEntMan.SpawnEntity("BF14ClothingUniformJumpsuitMilitaryColorBlueTDM", coordinates);
            Assert.That(SEntMan.System<InventorySystem>().TryEquip(wearer, uniform, "jumpsuit", silent: true, force: true));
            Assert.That(SComp<BF14ConquestFactionComponent>(wearer).Faction, Is.EqualTo(BF14ConquestFaction.Nato));

            var redWearer = SEntMan.SpawnEntity("MobHuman", coordinates);
            var redUniform = SEntMan.SpawnEntity("BF14ClothingUniformJumpsuitMilitaryColorRedReconTDM", coordinates);
            Assert.That(SEntMan.System<InventorySystem>().TryEquip(redWearer, redUniform, "jumpsuit", silent: true, force: true));
            Assert.That(SComp<BF14ConquestFactionComponent>(redWearer).Faction, Is.EqualTo(BF14ConquestFaction.Warpact));

            point = SEntMan.SpawnEntity("BF14TestConquestPoint", coordinates);
            manager = SEntMan.SpawnEntity("BF14ConquestManager", coordinates);
            station = SSpawn(null);
            SEntMan.AddComponent<StationDataComponent>(station);
            SEntMan.AddComponent<BF14ConquestManagerComponent>(station);
            SEntMan.System<StationSystem>().AddGridToStation(station, map.Grid);
            SEntMan.EventBus.RaiseLocalEvent(point, new ActivateInWorldEvent(wearer, point, complex: true));
        });

        await Pair.RunTicksSync(30);
        await Server.WaitAssertion(() =>
        {
            Assert.That(SComp<BF14ConquestPointComponent>(point).Owner, Is.EqualTo(BF14ConquestFaction.Nato));
            Assert.That(SComp<BF14ConquestManagerComponent>(manager).Tickets[BF14ConquestFaction.Nato], Is.GreaterThan(1f));
            Assert.That(SComp<BF14ConquestManagerComponent>(station).Tickets[BF14ConquestFaction.Nato], Is.GreaterThan(1f));
        });
    }
}
