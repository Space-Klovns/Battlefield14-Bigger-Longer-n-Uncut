using System;
using System.Linq;
using Content.IntegrationTests.Fixtures;
using Content.Server.Spawners.Components;
using Content.Shared._KS14.Weapons.LaserPointer;
using Content.Shared.Containers.ItemSlots;
using Content.Shared.Light.EntitySystems;
using Content.Shared.Preferences.Loadouts;
using Content.Shared.Storage;
using Content.Shared.Weapons.Ranged.Components;
using Content.Shared.Weapons.Ranged.Events;
using Robust.Shared.GameObjects;

namespace Content.IntegrationTests.Tests._Battlefield14.Weapons;

[TestFixture]
public sealed class BF14TimedWeaponSpawnerTest : GameTest
{
    public override PoolSettings PoolSettings => PsDisconnected;

    [Test]
    public async Task SwatLongarmChoicesSupplyFilledCases()
    {
        var map = await Pair.CreateTestMap();
        await Server.WaitAssertion(() =>
        {
            var group = SProtoMan.Index<LoadoutGroupPrototype>("BF14SWATLongarms");
            Assert.That(group.MinLimit, Is.EqualTo(1));
            Assert.That(group.MaxLimit, Is.EqualTo(1));
            Assert.That(group.Loadouts, Has.Count.EqualTo(4));
            foreach (var (loadoutId, caseId, gunId, ammoId, ammoCount) in new[]
                     {
                         ("BF14SWATLongarmAR15Police", "BF14WeaponCaseLongUSAR15Police", "BF14WeaponRifleUSAR15Police", "BF14MagazineRifleSTANAG", 5),
                         ("BF14SWATLongarmMP5", "BF14WeaponCaseLongDEMP5A4", "BF14WeaponSubmachinegunDEMP5A4", "BF14MagazineSubmachinegunMP5", 5),
                         ("BF14SWATLongarmUMP45", "BF14WeaponCaseLongDEUMP45", "BF14WeaponSubmachinegunDEUMP45", "BF14MagazineSubmachinegunUMP45", 5),
                         ("BF14SWATLongarmM870", "BF14WeaponCaseLongUSM870", "BF14WeaponShotgunUSM870", "BF14ShellBox12GaugeBuckshot", 2),
                     })
            {
                Assert.That(group.Loadouts.Any(id => id.Id == loadoutId), Is.True, loadoutId);
                var loadout = SProtoMan.Index<LoadoutPrototype>(loadoutId);
                Assert.That(loadout.Inhand.Select(id => id.Id), Is.EqualTo(new[] { caseId }), loadoutId);
                var weaponCase = SEntMan.SpawnEntity(caseId, map.GridCoords);
                var contents = SComp<StorageComponent>(weaponCase).Container.ContainedEntities;
                Assert.That(contents.Count(uid => SEntMan.GetComponent<MetaDataComponent>(uid).EntityPrototype?.ID == gunId), Is.EqualTo(1), caseId);
                Assert.That(contents.Count(uid => SEntMan.GetComponent<MetaDataComponent>(uid).EntityPrototype?.ID == ammoId), Is.EqualTo(ammoCount), caseId);
            }
        });
    }

    [Test]
    public async Task CasesAreFilledAndTimedSpawnerProducesItsSelection()
    {
        var map = await Pair.CreateTestMap();
        await Server.WaitAssertion(() =>
        {
            foreach (var (caseId, gunId) in new[]
                     {
                         ("BF14WeaponCaseShortUSM1911", "BF14WeaponPistolUSM1911"),
                         ("BF14WeaponCaseShortDEUSP9", "BF14WeaponPistolDEUSP9"),
                         ("BF14WeaponCaseShortDEUSPMatch", "BF14WeaponPistolDEUSPMatch"),
                         ("BF14WeaponCaseShortDEUSP45", "BF14WeaponPistolDEUSP45"),
                         ("BF14WeaponCaseShortBEFiveSeven", "BF14WeaponPistolBEFiveSeven"),
                         ("BF14WeaponCaseShortRUSR1MP", "BF14WeaponPistolRUSR1MP"),
                         ("BF14WeaponCaseShortRUTT33", "BF14WeaponPistolRUTT33"),
                     })
            {
                var weaponCase = SEntMan.SpawnEntity(caseId, map.GridCoords);
                var contents = SComp<StorageComponent>(weaponCase).Container.ContainedEntities;
                Assert.That(contents, Has.Count.EqualTo(4), caseId);
                Assert.That(contents.Any(uid => SEntMan.GetComponent<MetaDataComponent>(uid).EntityPrototype?.ID == gunId), Is.True, caseId);
                SEntMan.DeleteEntity(weaponCase);
            }

            var mp5Case = SEntMan.SpawnEntity("BF14WeaponCaseLongDEMP510", map.GridCoords);
            var mp5Contents = SComp<StorageComponent>(mp5Case).Container.ContainedEntities;
            Assert.That(mp5Contents, Has.Count.EqualTo(6));
            var mp5 = mp5Contents.Single(uid => SEntMan.GetComponent<MetaDataComponent>(uid).EntityPrototype?.ID == "BF14WeaponSubmachinegunDEMP510");
            Assert.That(SComp<ChamberMagazineAmmoProviderComponent>(mp5).AutoOpenBoltOnEmpty, Is.True);
            var slots = SEntMan.System<ItemSlotsSystem>();
            Assert.That(SEntMan.GetComponent<MetaDataComponent>(slots.GetItemOrNull(mp5, "gun_magazine")!.Value).EntityPrototype?.ID, Is.EqualTo("BF14MagazineSubmachinegunMP510"));
            Assert.That(SEntMan.GetComponent<MetaDataComponent>(slots.GetItemOrNull(mp5, "gun_chamber")!.Value).EntityPrototype?.ID, Is.EqualTo("BF14CartridgePistol10x25"));
            SEntMan.System<UnpoweredFlashlightSystem>().TryToggleLight(mp5);
            Assert.That(SComp<Robust.Server.GameObjects.PointLightComponent>(mp5).Enabled, Is.True);

            var germanMarker = SEntMan.SpawnEntity("BF14TimedSpawnerWeaponSubmachinegunDE", map.GridCoords);
            Assert.That(SComp<TimedSpawnerComponent>(germanMarker).Prototypes.Any(id => id.Id == "BF14WeaponCaseLongDEMP510"), Is.True);

            var m27Case = SEntMan.SpawnEntity("BF14WeaponCaseLongUSM27RWK", map.GridCoords);
            var m27Contents = SComp<StorageComponent>(m27Case).Container.ContainedEntities;
            Assert.That(m27Contents, Has.Count.EqualTo(6));
            Assert.That(m27Contents.Count(uid => SEntMan.GetComponent<MetaDataComponent>(uid).EntityPrototype?.ID == "BF14MagazineRifleSTANAG"), Is.EqualTo(5));
            var m27 = m27Contents.Single(uid => SEntMan.GetComponent<MetaDataComponent>(uid).EntityPrototype?.ID == "BF14WeaponRifleUSM27RWK");
            Assert.That(SEntMan.GetComponent<MetaDataComponent>(slots.GetItemOrNull(m27, "gun_magazine")!.Value).EntityPrototype?.ID, Is.EqualTo("BF14MagazineRifleSTANAG"));
            var usMarker = SEntMan.SpawnEntity("BF14TimedSpawnerWeaponRifleUS", map.GridCoords);
            Assert.That(SComp<TimedSpawnerComponent>(usMarker).Prototypes.Any(id => id.Id == "BF14WeaponCaseLongUSM27RWK"), Is.True);

            var f2000Case = SEntMan.SpawnEntity("BF14WeaponCaseLongBEF2000", map.GridCoords);
            var f2000Contents = SComp<StorageComponent>(f2000Case).Container.ContainedEntities;
            Assert.That(f2000Contents, Has.Count.EqualTo(6));
            Assert.That(f2000Contents.Count(uid => SEntMan.GetComponent<MetaDataComponent>(uid).EntityPrototype?.ID == "BF14MagazineRifleSTANAG"), Is.EqualTo(5));
            var f2000 = f2000Contents.Single(uid => SEntMan.GetComponent<MetaDataComponent>(uid).EntityPrototype?.ID == "BF14WeaponRifleBEF2000");
            Assert.That(SEntMan.HasComponent<LaserPointerComponent>(f2000), Is.True);
            Assert.That(SComp<ChamberMagazineAmmoProviderComponent>(f2000).AutoOpenBoltOnEmpty, Is.False);
            Assert.That(SEntMan.GetComponent<MetaDataComponent>(slots.GetItemOrNull(f2000, "gun_magazine")!.Value).EntityPrototype?.ID, Is.EqualTo("BF14MagazineRifleSTANAG"));

            var osiprCase = SEntMan.SpawnEntity("BF14WeaponCaseLongCMBOSIPR", map.GridCoords);
            var osiprContents = SComp<StorageComponent>(osiprCase).Container.ContainedEntities;
            Assert.That(osiprContents, Has.Count.EqualTo(6));
            Assert.That(osiprContents.Count(uid => SEntMan.GetComponent<MetaDataComponent>(uid).EntityPrototype?.ID == "BF14PulsePlug"), Is.EqualTo(5));
            var osipr = osiprContents.Single(uid => SEntMan.GetComponent<MetaDataComponent>(uid).EntityPrototype?.ID == "BF14WeaponRifleCMB");
            var plug = slots.GetItemOrNull(osipr, "gun_magazine");
            Assert.That(plug, Is.Not.Null);
            Assert.That(SEntMan.GetComponent<MetaDataComponent>(plug!.Value).EntityPrototype?.ID, Is.EqualTo("BF14PulsePlug"));
            var ammoCount = new GetAmmoCountEvent();
            SEntMan.EventBus.RaiseLocalEvent(osipr, ref ammoCount);
            Assert.That(ammoCount.Count, Is.EqualTo(30));
            var fire = new TakeAmmoEvent(29, [], map.GridCoords, null);
            SEntMan.EventBus.RaiseLocalEvent(osipr, fire);
            Assert.That(fire.Ammo, Has.Count.EqualTo(29));
            Assert.That(fire.Ammo.All(shot => shot.Entity != null && SEntMan.GetComponent<MetaDataComponent>(shot.Entity.Value).EntityPrototype?.ID == "BF14BulletRiflePulse"), Is.True);
            ammoCount = new GetAmmoCountEvent();
            SEntMan.EventBus.RaiseLocalEvent(osipr, ref ammoCount);
            Assert.That(ammoCount.Count, Is.EqualTo(1));
            var lastShot = new TakeAmmoEvent(1, [], map.GridCoords, null);
            SEntMan.EventBus.RaiseLocalEvent(osipr, lastShot);
            Assert.That(lastShot.Ammo, Has.Count.EqualTo(1));
            Assert.That(slots.GetItemOrNull(osipr, "gun_magazine"), Is.Null, "empty pulse plug should eject");
            var rifleMarker = SEntMan.SpawnEntity("BF14TimedSpawnerWeaponRifle", map.GridCoords);
            var rifleChoices = SComp<TimedSpawnerComponent>(rifleMarker).Prototypes;
            Assert.That(rifleChoices, Has.Count.EqualTo(32));
            Assert.That(rifleChoices.Any(id => id.Id == "BF14WeaponCaseLongBEF2000"), Is.True);
            Assert.That(rifleChoices.Any(id => id.Id == "BF14WeaponCaseLongCZVZ58"), Is.True);
            Assert.That(rifleChoices.Any(id => id.Id == "BF14WeaponCaseLongCMBOSIPR"), Is.True);

            var vzCase = SEntMan.SpawnEntity("BF14WeaponCaseLongCZVZ58", map.GridCoords);
            var vzContents = SComp<StorageComponent>(vzCase).Container.ContainedEntities;
            Assert.That(vzContents, Has.Count.EqualTo(6));
            Assert.That(vzContents.Count(uid => SEntMan.GetComponent<MetaDataComponent>(uid).EntityPrototype?.ID == "BF14MagazineRifleVZ58"), Is.EqualTo(5));
            var vz = vzContents.Single(uid => SEntMan.GetComponent<MetaDataComponent>(uid).EntityPrototype?.ID == "BF14WeaponRifleCZVZ58");
            var loadedVzMagazine = slots.GetItemOrNull(vz, "gun_magazine");
            Assert.That(loadedVzMagazine, Is.Not.Null);
            Assert.That(SEntMan.GetComponent<MetaDataComponent>(loadedVzMagazine!.Value).EntityPrototype?.ID, Is.EqualTo("BF14MagazineRifleVZ58"));
            SEntMan.DeleteEntity(loadedVzMagazine.Value);
            var akMagazine = SEntMan.SpawnEntity("BF14MagazineRifleAKM", map.GridCoords);
            Assert.That(slots.TryInsert(vz, "gun_magazine", akMagazine, user: null), Is.False, "vz. 58 should reject AKM magazines");
            var vzMagazine = SEntMan.SpawnEntity("BF14MagazineRifleVZ58", map.GridCoords);
            Assert.That(slots.TryInsert(vz, "gun_magazine", vzMagazine, user: null), Is.True, "vz. 58 should accept its own magazines");

            var shotgunCase = SEntMan.SpawnEntity("BF14WeaponCaseLongRUMP43C1", map.GridCoords);
            var shotgunContents = SComp<StorageComponent>(shotgunCase).Container.ContainedEntities;
            Assert.That(shotgunContents, Has.Count.EqualTo(3));
            Assert.That(shotgunContents.Count(uid => SEntMan.GetComponent<MetaDataComponent>(uid).EntityPrototype?.ID == "BF14ShellBox12GaugeBuckshot"), Is.EqualTo(2));
            var shotgun = shotgunContents.Single(uid => SEntMan.GetComponent<MetaDataComponent>(uid).EntityPrototype?.ID == "BF14WeaponShotgunRUMP43C1");
            var chambers = SComp<RevolverAmmoProviderComponent>(shotgun);
            Assert.That(chambers.Capacity, Is.EqualTo(2));
            Assert.That(chambers.Chambers.Count(loaded => loaded == true), Is.EqualTo(2));
            Assert.That(chambers.FillPrototype?.Id, Is.EqualTo("BF14CartridgeShotgun12GaugeBuckshot"));
            var shotgunMarker = SEntMan.SpawnEntity("BF14TimedSpawnerWeaponShotgun", map.GridCoords);
            Assert.That(SComp<TimedSpawnerComponent>(shotgunMarker).Prototypes.Any(id => id.Id == "BF14WeaponCaseLongRUMP43C1"), Is.True);

            var bonesawCase = SEntMan.SpawnEntity("BF14WeaponCaseLongBrigadorBonesaw", map.GridCoords);
            var bonesawContents = SComp<StorageComponent>(bonesawCase).Container.ContainedEntities;
            Assert.That(bonesawContents, Has.Count.EqualTo(3));
            Assert.That(bonesawContents.Count(uid => SEntMan.GetComponent<MetaDataComponent>(uid).EntityPrototype?.ID == "BF14MagazineBeltBoxBonesaw"), Is.EqualTo(2));
            var bonesaw = bonesawContents.Single(uid => SEntMan.GetComponent<MetaDataComponent>(uid).EntityPrototype?.ID == "BF14WeaponMachineGunBrigadorBonesaw");
            Assert.That(SEntMan.HasComponent<LaserPointerComponent>(bonesaw), Is.True);
            Assert.That(SComp<GunComponent>(bonesaw).ShotsPerBurst, Is.EqualTo(3));
            Assert.That(SEntMan.GetComponent<MetaDataComponent>(slots.GetItemOrNull(bonesaw, "gun_magazine")!.Value).EntityPrototype?.ID, Is.EqualTo("BF14MagazineBeltBoxBonesaw"));
            Assert.That(SEntMan.GetComponent<MetaDataComponent>(slots.GetItemOrNull(bonesaw, "gun_chamber")!.Value).EntityPrototype?.ID, Is.EqualTo("BF14CartridgeRifle792x57TracerRed"));
            var machinegunMarker = SEntMan.SpawnEntity("BF14TimedSpawnerWeaponMachinegun", map.GridCoords);
            Assert.That(SComp<TimedSpawnerComponent>(machinegunMarker).IntervalSeconds, Is.EqualTo(TimeSpan.FromMinutes(3)));
            Assert.That(SComp<TimedSpawnerComponent>(machinegunMarker).Prototypes.Any(id => id.Id == "BF14WeaponCaseLongBrigadorBonesaw"), Is.True);

            var marker = SEntMan.SpawnEntity("BF14TimedSpawnerWeaponSubmachinegun", map.GridCoords);
            var timer = SComp<TimedSpawnerComponent>(marker);
            Assert.That(timer.IntervalSeconds, Is.EqualTo(TimeSpan.FromSeconds(60)));
            Assert.That(timer.Prototypes.Any(id => id.Id == "BF14WeaponCaseLongDEUMP45"), Is.True);
            timer.Prototypes.Clear();
            timer.Prototypes.Add("BF14WeaponCaseLongDEUMP45");
            timer.NextFire = Server.Timing.CurTime;
        });

        await Pair.RunTicksSync(3);
        await Server.WaitAssertion(() =>
            Assert.That(SEntMan.EntityQuery<MetaDataComponent>().Any(meta => meta.EntityPrototype?.ID == "BF14WeaponCaseLongDEUMP45"), Is.True));
    }
}
