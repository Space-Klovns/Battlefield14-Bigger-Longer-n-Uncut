using System.Collections.Generic;
using Content.IntegrationTests.Fixtures;
using Content.Server.Station.Systems;
using Content.Shared.Inventory;
using Content.Shared.Preferences;
using Content.Shared.Preferences.Loadouts;
using Content.Shared.Roles;
using Content.Shared.Storage.EntitySystems;
using Robust.Shared.GameObjects;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests._Battlefield14.Conquest;

[TestFixture]
public sealed class BF14TDMLoadoutTest : GameTest
{
    public override PoolSettings PoolSettings => PsDisconnected;

    [Test]
    public async Task RiflemenSpawnWithTheirDefaultAndSelectedLoadouts()
    {
        var map = await Pair.CreateTestMap();
        await Server.WaitAssertion(() =>
        {
            var spawning = SEntMan.System<StationSpawningSystem>();
            var inventory = SEntMan.System<InventorySystem>();
            foreach (var (job, rifle) in new[]
                     {
                         ("TDMBlue", "BF14WeaponRifleDEG36K"),
                         ("TDMRed", "BF14WeaponRifleRUAK74M"),
                     })
            {
                var mob = spawning.SpawnPlayerMob(map.GridCoords, (ProtoId<JobPrototype>) job, new HumanoidCharacterProfile(), null);
                Assert.That(inventory.TryGetSlotEntity(mob, "suitstorage", out var weapon), Is.True, job);
                Assert.That(SEntMan.GetComponent<MetaDataComponent>(weapon!.Value).EntityPrototype?.ID, Is.EqualTo(rifle), job);
                Assert.That(inventory.TryGetSlotEntity(mob, "wallet", out var wallet), Is.True, job);
                Assert.That(SEntMan.GetComponent<MetaDataComponent>(wallet!.Value).EntityPrototype?.ID, Is.EqualTo("BF14WalletLeatherBrown"), job);
                var cash = SEntMan.SpawnEntity("SpaceCash", map.GridCoords);
                Assert.That(SEntMan.System<SharedStorageSystem>().Insert(wallet.Value, cash, out _, playSound: false), Is.True, "wallet accepts cash");
                var crowbar = SEntMan.SpawnEntity("CrowbarRed", map.GridCoords);
                Assert.That(SEntMan.System<SharedStorageSystem>().Insert(wallet.Value, crowbar, out _, playSound: false), Is.False, "wallet rejects tools");
                SEntMan.DeleteEntity(crowbar);
                SEntMan.DeleteEntity(mob);
            }

            var profile = new HumanoidCharacterProfile();
            var loadout = new RoleLoadout("JobTDMBlue");
            loadout.SelectedLoadouts["BF14TDMLongarmBlue"] = new List<Loadout> { new() { Prototype = "BF14TDMXM8" } };
            loadout.SelectedLoadouts["BF14TDMWebbingBlue"] = new List<Loadout> { new() { Prototype = "BF14TDMWebbingBlueGlowsticks" } };
            loadout.SelectedLoadouts["BF14TDMWallet"] = new List<Loadout> { new() { Prototype = "BF14TDMBlackWallet" } };
            profile.SetLoadout(loadout);
            var selected = spawning.SpawnPlayerMob(map.GridCoords, (ProtoId<JobPrototype>) "TDMBlue", profile, null);
            Assert.That(inventory.TryGetSlotEntity(selected, "suitstorage", out var selectedWeapon), Is.True);
            Assert.That(SEntMan.GetComponent<MetaDataComponent>(selectedWeapon!.Value).EntityPrototype?.ID, Is.EqualTo("BF14WeaponRifleUSXM8"));
            Assert.That(inventory.TryGetSlotEntity(selected, "webbing", out var webbing), Is.True);
            Assert.That(SEntMan.GetComponent<MetaDataComponent>(webbing!.Value).EntityPrototype?.ID, Is.EqualTo("BF14ClothingWebbingVestBlackFilledGlowsticksBlue"));
            Assert.That(inventory.TryGetSlotEntity(selected, "wallet", out var selectedWallet), Is.True);
            Assert.That(SEntMan.GetComponent<MetaDataComponent>(selectedWallet!.Value).EntityPrototype?.ID, Is.EqualTo("BF14WalletLeatherBlack"));
            SEntMan.DeleteEntity(selected);
        });
    }
}
