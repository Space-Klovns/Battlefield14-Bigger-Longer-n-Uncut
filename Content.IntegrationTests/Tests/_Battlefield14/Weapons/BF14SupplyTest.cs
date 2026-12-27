#nullable enable
using System.Linq;
using Content.IntegrationTests.Fixtures;
using Content.Server.Light.EntitySystems;
using Content.Shared.Chemistry.EntitySystems;
using Content.Shared.Chemistry.Reagent;
using Content.Shared.FixedPoint;
using Content.Shared.Inventory;
using Content.Shared.Light.Components;
using Content.Shared.Radio.Components;
using Content.Shared.Storage;
using Content.Shared.Storage.Components;
using Robust.Shared.Containers;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;

namespace Content.IntegrationTests.Tests._Battlefield14.Weapons;

[TestFixture]
public sealed class BF14SupplyTest : GameTest
{
    public override PoolSettings PoolSettings => PsDisconnected;

    [TestPrototypes]
    private const string Prototypes = @"
- type: entity
  id: BF14TestAssaultBeltFilled
  parent: BF14ClothingBeltAssault
  components:
  - type: StorageFill
    contents:
    - id: BF14MagazinePistolGlock20
      amount: 2
    - id: BF14MagazineRifleG36
      amount: 5
";

    [Test]
    public async Task RestoredCasesSpawnTheirContents()
    {
        var server = Pair.Server;
        var map = await Pair.CreateTestMap();
        await server.WaitAssertion(() =>
        {
            var origin = new EntityCoordinates(map.MapUid, 0, 0);
            var wearer = SSpawnAtPosition("MobHuman", origin);
            var inventory = SEntMan.System<InventorySystem>();
            var lights = SEntMan.System<HandheldLightSystem>();
            var standardLight = SSpawnAtPosition("BF14FlashlightMilitaryUS", origin);
            var alternateLight = SSpawnAtPosition("BF14FlashlightMilitaryAlt", origin);
            Assert.That(inventory.TryEquip(wearer, standardLight, "leftarmband", silent: true));
            Assert.That(inventory.TryEquip(wearer, alternateLight, "rightarmband", silent: true));
            Assert.That(lights.TurnOn(wearer, (standardLight, SComp<HandheldLightComponent>(standardLight))), Is.True);
            Assert.That(lights.TurnOn(wearer, (alternateLight, SComp<HandheldLightComponent>(alternateLight))), Is.True);
            Assert.That(SComp<Robust.Server.GameObjects.PointLightComponent>(standardLight).Enabled, Is.True);
            Assert.That(SComp<Robust.Server.GameObjects.PointLightComponent>(alternateLight).Enabled, Is.True);
            var belt = SSpawnAtPosition("BF14TestAssaultBeltFilled", origin);
            Assert.That(SEntMan.GetComponent<StorageComponent>(belt).Container.ContainedEntities.Count, Is.EqualTo(7),
                "the assault belt should fit the source blue rifleman's magazines");
            var usHeadset = SSpawnAtPosition("BF14ClothingHeadsetAltUS", origin);
            var ruHeadset = SSpawnAtPosition("BF14ClothingHeadsetAltRU", origin);
            var usChannels = SEntMan.GetComponent<EncryptionKeyHolderComponent>(usHeadset);
            var ruChannels = SEntMan.GetComponent<EncryptionKeyHolderComponent>(ruHeadset);
            Assert.That(usChannels.Channels.Contains("BF14USRadio"), Is.True);
            Assert.That(ruChannels.Channels.Contains("BF14RURadio"), Is.True);
            Assert.That(usChannels.Channels.Contains("Common"), Is.True);
            Assert.That(ruChannels.Channels.Contains("Common"), Is.True);
            Assert.That(usChannels.DefaultChannel, Is.EqualTo("BF14USRadio"));
            Assert.That(ruChannels.DefaultChannel, Is.EqualTo("BF14RURadio"));
            var deCommand = SSpawnAtPosition("BF14ClothingHeadsetAltDECommand", origin);
            var ruCommand = SSpawnAtPosition("BF14ClothingHeadsetAltRUCommand", origin);
            var deCommandChannels = SEntMan.GetComponent<EncryptionKeyHolderComponent>(deCommand);
            var ruCommandChannels = SEntMan.GetComponent<EncryptionKeyHolderComponent>(ruCommand);
            Assert.That(deCommandChannels.DefaultChannel, Is.EqualTo("BF14DERadio"));
            Assert.That(deCommandChannels.Channels.Contains("BF14CharlieRadio"), Is.True);
            Assert.That(ruCommandChannels.DefaultChannel, Is.EqualTo("BF14RURadio"));
            Assert.That(ruCommandChannels.Channels.Contains("BF14VladRadio"), Is.True);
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

            var rdgBox = SSpawnAtPosition("BF14BoxGrenadesRDG2", origin);
            var grenades = SComp<StorageComponent>(rdgBox).Container.ContainedEntities;
            Assert.That(grenades.Count, Is.EqualTo(8));
            Assert.That(grenades.All(uid => SComp<MetaDataComponent>(uid).EntityPrototype?.ID == "BF14SmokeGrenadeRURDG"));

            var boots = SSpawnAtPosition("BF14ClothingShoesBootsJackFilledRU", origin);
            var knife = SEntMan.System<SharedContainerSystem>().GetContainer(boots, "item").ContainedEntities.Single();
            Assert.That(SComp<MetaDataComponent>(knife).EntityPrototype?.ID, Is.EqualTo("FHKnife6h4"));

            var solutions = SEntMan.System<SharedSolutionContainerSystem>();
            foreach (var id in new[] { "BF14BiofoamCanister", "BF14BiofoamCanisterRed" })
            {
                var canister = SSpawnAtPosition(id, origin);
                Assert.That(solutions.TryGetSolution(canister, "hypospray", out _, out var solution));
                Assert.That(solution!.GetReagentQuantity(new ReagentId("Biofoam", null)), Is.EqualTo(FixedPoint2.New(10)));
            }

            var checkedKits = 0;
            var checkedPouches = 0;
            foreach (var (prototype, fill) in Pair.GetPrototypesWithComponent<StorageFillComponent>())
            {
                var weaponCase = prototype.ID.StartsWith("BF14WeaponCaseLong");
                var filledPouch = prototype.ID.StartsWith("BF14Pouch") && prototype.ID.Contains("Filled");
                if (!weaponCase && !filledPouch)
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
            Assert.That(checkedPouches, Is.GreaterThanOrEqualTo(44));
        });
    }
}
