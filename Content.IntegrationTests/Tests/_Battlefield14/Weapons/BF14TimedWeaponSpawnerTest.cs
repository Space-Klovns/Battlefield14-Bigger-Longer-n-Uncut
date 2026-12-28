using System;
using System.Linq;
using Content.IntegrationTests.Fixtures;
using Content.Server.Spawners.Components;
using Content.Shared.Storage;
using Robust.Shared.GameObjects;

namespace Content.IntegrationTests.Tests._Battlefield14.Weapons;

[TestFixture]
public sealed class BF14TimedWeaponSpawnerTest : GameTest
{
    public override PoolSettings PoolSettings => PsDisconnected;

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
