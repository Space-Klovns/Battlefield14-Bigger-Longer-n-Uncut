#nullable enable
using System.Linq;
using Content.IntegrationTests.Fixtures;
using Content.Shared.Storage;
using Content.Shared.Storage.Components;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;

namespace Content.IntegrationTests.Tests._Battlefield14.Weapons;

[TestFixture]
public sealed class BF14SupplyTest : GameTest
{
    public override PoolSettings PoolSettings => PsDisconnected;

    [Test]
    public async Task RestoredCasesSpawnTheirContents()
    {
        var server = Pair.Server;
        var map = await Pair.CreateTestMap();
        await server.WaitAssertion(() =>
        {
            var origin = new EntityCoordinates(map.MapUid, 0, 0);
            var umpCase = SSpawnAtPosition("BF14WeaponCaseLongDEUMP45", origin);
            var contents = SEntMan.GetComponent<StorageComponent>(umpCase).Container.ContainedEntities;
            Assert.That(contents.Count, Is.EqualTo(6));
            Assert.That(contents.Count(uid => SEntMan.GetComponent<MetaDataComponent>(uid).EntityPrototype?.ID ==
                                               "BF14WeaponSubmachinegunDEUMP45"), Is.EqualTo(1));
            Assert.That(contents.Count(uid => SEntMan.GetComponent<MetaDataComponent>(uid).EntityPrototype?.ID ==
                                               "BF14MagazineSubmachinegunUMP45"), Is.EqualTo(5));

            var smokeBox = SSpawnAtPosition("BF14BoxMagazine40x46ChemicalSmoke", origin);
            var rounds = SEntMan.GetComponent<StorageComponent>(smokeBox).Container.ContainedEntities;
            Assert.That(rounds.Count, Is.EqualTo(8));
            Assert.That(rounds.All(uid => SEntMan.GetComponent<MetaDataComponent>(uid).EntityPrototype?.ID ==
                                          "BF14Cartridge40x46mmChemicalSmokeInfantry"), Is.True);

            var checkedKits = 0;
            var checkedPouches = 0;
            foreach (var (prototype, fill) in Pair.GetPrototypesWithComponent<StorageFillComponent>())
            {
                var weaponCase = prototype.ID.StartsWith("BF14WeaponCaseLong");
                var medicalPouch = prototype.ID.StartsWith("BF14PouchFirstAidFilled") ||
                                   prototype.ID.StartsWith("BF14PouchMedkitFilled");
                if (!weaponCase && !medicalPouch)
                    continue;

                if (weaponCase)
                    checkedKits++;
                else
                    checkedPouches++;
                var kit = SSpawnAtPosition(prototype.ID, origin);
                var items = SEntMan.GetComponent<StorageComponent>(kit).Container.ContainedEntities;
                foreach (var entry in fill.Contents)
                {
                    var expectedId = entry.PrototypeId?.Id;
                    Assert.That(items.Count(uid => SEntMan.GetComponent<MetaDataComponent>(uid).EntityPrototype?.ID == expectedId),
                        Is.EqualTo(entry.Amount), $"{prototype.ID} did not store all of {expectedId}");
                }
            }
            Assert.That(checkedKits, Is.GreaterThanOrEqualTo(70));
            Assert.That(checkedPouches, Is.EqualTo(4));
        });
    }
}
