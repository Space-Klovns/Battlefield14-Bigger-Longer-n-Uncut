using System.Linq;
using Content.IntegrationTests.Fixtures;
using Content.Server.Spawners.Components;
using Content.Server.Station.Systems;
using Content.Shared.Containers.ItemSlots;
using Content.Shared.Hands.EntitySystems;
using Content.Shared.Inventory;
using Content.Shared.NPC.Components;
using Content.Shared.NPC.Prototypes;
using Content.Shared.PDA;
using Content.Shared.Preferences;
using Content.Shared.Roles;
using Content.Shared.Storage;
using Robust.Shared.GameObjects;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests._Battlefield14.Conquest;

[TestFixture]
public sealed class BF14SWATLoadoutTest : GameTest
{
    public override PoolSettings PoolSettings => PsDisconnected;

    [Test]
    public async Task SwatJobsSpawnWithLoadoutsAndFilledBelts()
    {
        var map = await Pair.CreateTestMap();
        await Server.WaitAssertion(() =>
        {
            var spawning = SEntMan.System<StationSpawningSystem>();
            var inventory = SEntMan.System<InventorySystem>();
            var hands = SEntMan.System<SharedHandsSystem>();
            var slots = SEntMan.System<ItemSlotsSystem>();
            foreach (var (job, cardId) in new[]
                     {
                         ("USPDSWATOfficer", "BF14USPDSWATOfficerIDCard"),
                         ("USPDSWATSquadLeader", "BF14USPDSWATSquadLeaderIDCard"),
                         ("USPDSWATLieutenant", "BF14USPDSWATLieutenantIDCard"),
                     })
            {
                var mob = spawning.SpawnPlayerMob(map.GridCoords, (ProtoId<JobPrototype>) job, new HumanoidCharacterProfile(), null);
                Assert.That(SComp<NpcFactionMemberComponent>(mob).Factions, Does.Contain(new ProtoId<NpcFactionPrototype>("BF14USPD")), job);
                Assert.That(hands.EnumerateHeld(mob).Any(uid => SEntMan.GetComponent<MetaDataComponent>(uid).EntityPrototype?.ID == "BF14WeaponCaseLongUSAR15Police"), Is.True, job);
                Assert.That(inventory.TryGetSlotEntity(mob, "id", out var pda), Is.True, job);
                var card = SComp<PdaComponent>(pda!.Value).ContainedId;
                Assert.That(card, Is.Not.Null, job);
                Assert.That(SEntMan.GetComponent<MetaDataComponent>(card!.Value).EntityPrototype?.ID, Is.EqualTo(cardId), job);
                Assert.That(inventory.TryGetSlotEntity(mob, "belt", out var belt), Is.True, job);
                Assert.That(SEntMan.GetComponent<MetaDataComponent>(belt!.Value).EntityPrototype?.ID, Is.EqualTo("BF14ClothingBeltStationSecurityFilledSWAT"), job);
                var pistol = slots.GetItemOrNull(belt.Value, "item");
                Assert.That(pistol, Is.Not.Null, job);
                Assert.That(SEntMan.GetComponent<MetaDataComponent>(pistol!.Value).EntityPrototype?.ID, Is.EqualTo("BF14WeaponPistolDEUSP9"), job);
                var contents = SComp<StorageComponent>(belt.Value).Container.ContainedEntities;
                Assert.That(contents.Count(uid => SEntMan.GetComponent<MetaDataComponent>(uid).EntityPrototype?.ID == "BF14MagazinePistolUSP9"), Is.EqualTo(2), job);
                Assert.That(contents.Count(uid => SEntMan.GetComponent<MetaDataComponent>(uid).EntityPrototype?.ID == "Handcuffs"), Is.EqualTo(2), job);
                Assert.That(contents.Any(uid => SEntMan.GetComponent<MetaDataComponent>(uid).EntityPrototype?.ID == "FlashlightSeclite"), Is.True, job);
                Assert.That(inventory.TryGetSlotEntity(mob, "back", out var backpack), Is.True, job);
                var supplies = SComp<StorageComponent>(backpack!.Value).Container.ContainedEntities;
                Assert.That(supplies.Any(uid => SEntMan.GetComponent<MetaDataComponent>(uid).EntityPrototype?.ID == "KsClothingMaskGasM40"), Is.True, job);
                Assert.That(supplies.Any(uid => SEntMan.GetComponent<MetaDataComponent>(uid).EntityPrototype?.ID == "BF14Tourniquet"), Is.True, job);
                var marker = SEntMan.SpawnEntity("SpawnPoint" + job, map.GridCoords);
                Assert.That(SComp<SpawnPointComponent>(marker).Job, Is.EqualTo(new ProtoId<JobPrototype>(job)));
            }
        });
    }
}
