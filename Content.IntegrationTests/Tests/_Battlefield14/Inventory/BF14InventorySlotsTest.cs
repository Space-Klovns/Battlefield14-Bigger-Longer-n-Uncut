#nullable enable
using System.Linq;
using Content.IntegrationTests.Fixtures;
using Content.Shared.Inventory;
using Content.Shared.Storage;
using Content.Shared.Storage.EntitySystems;
using Robust.Shared.Containers;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests._Battlefield14.Inventory;

/// <summary>
///     The Mono and BF14 slots on the humanoid templates: each takes only its own clothing, and the webbing and helmet
///         slots need what they are worn on.
/// </summary>
[TestFixture]
public sealed class BF14InventorySlotsTest : GameTest
{
    public override PoolSettings PoolSettings => PsDisconnected;

    [TestPrototypes]
    private const string Prototypes = @"
- type: entity
  id: BF14TestSlotOuter
  components:
  - type: Item
  - type: Clothing
    slots: [ OUTERCLOTHING ]

- type: entity
  id: BF14TestSlotHead
  components:
  - type: Item
  - type: Clothing
    slots: [ HEAD ]

- type: entity
  id: BF14TestSlotJumpsuit
  components:
  - type: Item
  - type: Clothing
    slots: [ INNERCLOTHING ]

- type: entity
  id: BF14TestSlotWebbing
  components:
  - type: Item
  - type: Clothing
    slots: [ WEBBING ]

- type: entity
  id: BF14TestSlotHelmetCover
  components:
  - type: Item
  - type: Clothing
    slots: [ HELMETCOVER ]

- type: entity
  id: BF14TestSlotArmband
  components:
  - type: Item
  - type: Clothing
    slots: [ ARMBANDLEFT ]
";

    private static readonly EntProtoId Human = "MobHuman";
    private readonly EntProtoId _outer = "BF14TestSlotOuter";
    private readonly EntProtoId _head = "BF14TestSlotHead";
    private readonly EntProtoId _webbing = "BF14TestSlotWebbing";
    private readonly EntProtoId _helmetCover = "BF14TestSlotHelmetCover";
    private readonly EntProtoId _armband = "BF14TestSlotArmband";

    private static readonly string[] NewSlots =
        ["balaclava", "leftarmband", "rightarmband", "helmetcover", "helmetattachment", "suitstorage2", "webbing"];

    [Test]
    public async Task WebbingVestEquipsAndRejectsMagazine()
    {
        var server = Pair.Server;
        var testMap = await Pair.CreateTestMap();
        var inventory = server.System<InventorySystem>();
        var storage = server.System<SharedStorageSystem>();

        await server.WaitAssertion(() =>
        {
            var origin = new EntityCoordinates(testMap.MapUid, 0, 0);
            var human = SSpawnAtPosition(Human, origin);
            var vest = SSpawnAtPosition("BF14ClothingWebbingVestBlack", origin);
            var magazine = SSpawnAtPosition("BF14MagazinePistolUSP45", origin);
            var standardMagazine = SSpawnAtPosition("MagazinePistol", origin);
            var glowstick = SSpawnAtPosition("GlowstickGreen", origin);
            Assert.That(storage.CanInsert(vest, magazine, out _), Is.False);
            Assert.That(storage.CanInsert(vest, standardMagazine, out _), Is.False);
            Assert.That(storage.CanInsert(vest, glowstick, out _), Is.True);
            Assert.That(inventory.TryEquip(human, SSpawnAtPosition("BF14TestSlotJumpsuit", origin), "jumpsuit", silent: true, force: true), Is.True);
            var oldPouch = SSpawnAtPosition("BF14PouchFirstAid", origin);
            Assert.That(inventory.TryEquip(human, oldPouch, "webbing", silent: true), Is.False);
            Assert.That(inventory.TryEquip(human, vest, "webbing", silent: true), Is.True);

            var filled = SSpawnAtPosition("BF14ClothingWebbingVestBlackFilledGlowsticksGreen", origin);
            var contents = SEntMan.GetComponent<StorageComponent>(filled).Container.ContainedEntities;
            Assert.That(contents.Count, Is.EqualTo(10));
            Assert.That(contents.All(uid => SEntMan.GetComponent<MetaDataComponent>(uid).EntityPrototype?.ID == "GlowstickGreen"), Is.True);
        });
    }

    [Test]
    public async Task FilledBayonetSheathsContainCorrectKnifeAndEquip()
    {
        var server = Pair.Server;
        var testMap = await Pair.CreateTestMap();
        var inventory = server.System<InventorySystem>();
        var containers = server.System<SharedContainerSystem>();
        var cases = new[]
        {
            ("BF14ClothingArmbandSheathKnifeM7", "FHKnifeM7"),
            ("BF14ClothingArmbandSheathKnife6h3", "FHKnife6h3"),
            ("BF14ClothingArmbandSheathKnife6h4", "FHKnife6h4"),
        };

        await server.WaitAssertion(() =>
        {
            var origin = new EntityCoordinates(testMap.MapUid, 0, 0);
            foreach (var (sheathId, knifeId) in cases)
            {
                var human = SSpawnAtPosition(Human, origin);
                var sheath = SSpawnAtPosition(sheathId, origin);
                var knife = containers.GetContainer(sheath, "item").ContainedEntities.Single();
                Assert.That(SEntMan.GetComponent<MetaDataComponent>(knife).EntityPrototype?.ID, Is.EqualTo(knifeId));
                Assert.That(inventory.TryEquip(human, sheath, "leftarmband", silent: true), Is.True, sheathId);
            }
        });
    }

    [Test]
    public async Task HumanHasEveryNewSlot()
    {
        var server = Pair.Server;
        var testMap = await Pair.CreateTestMap();
        var inventorySystem = server.System<InventorySystem>();

        await server.WaitAssertion(() =>
        {
            var origin = new EntityCoordinates(testMap.MapUid, 0, 0);
            var humanUid = SSpawnAtPosition(Human, origin);
            foreach (var slot in NewSlots)
            {
                Assert.That(inventorySystem.HasSlot(humanUid, slot), Is.True, $"MobHuman has no {slot} slot");
            }
        });
    }

    [Test]
    public async Task WebbingNeedsJumpsuit()
    {
        var server = Pair.Server;
        var testMap = await Pair.CreateTestMap();
        var inventorySystem = server.System<InventorySystem>();

        await server.WaitAssertion(() =>
        {
            var origin = new EntityCoordinates(testMap.MapUid, 0, 0);
            var humanUid = SSpawnAtPosition(Human, origin);
            var webbingUid = SSpawnAtPosition(_webbing, origin);
            Assert.That(inventorySystem.TryEquip(humanUid, webbingUid, "webbing", silent: true), Is.False,
                "webbing went on with no jumpsuit");

            Assert.That(inventorySystem.TryEquip(humanUid, SSpawnAtPosition(_outer, origin), "outerClothing", silent: true, force: true), Is.True);
            Assert.That(inventorySystem.TryEquip(humanUid, webbingUid, "webbing", silent: true), Is.False,
                "outer clothing alone allowed webbing");
            Assert.That(inventorySystem.TryEquip(humanUid, SSpawnAtPosition("BF14TestSlotJumpsuit", origin), "jumpsuit", silent: true, force: true), Is.True);
            Assert.That(inventorySystem.TryEquip(humanUid, webbingUid, "webbing", silent: true), Is.True,
                "webbing did not go on with a jumpsuit");
        });
    }

    [Test]
    public async Task HelmetCoverNeedsHead()
    {
        var server = Pair.Server;
        var testMap = await Pair.CreateTestMap();
        var inventorySystem = server.System<InventorySystem>();

        await server.WaitAssertion(() =>
        {
            var origin = new EntityCoordinates(testMap.MapUid, 0, 0);
            var humanUid = SSpawnAtPosition(Human, origin);
            var coverUid = SSpawnAtPosition(_helmetCover, origin);
            Assert.That(inventorySystem.TryEquip(humanUid, coverUid, "helmetcover", silent: true), Is.False,
                "helmet cover went on with no helmet");

            Assert.That(inventorySystem.TryEquip(humanUid, SSpawnAtPosition(_head, origin), "head", silent: true, force: true), Is.True);
            Assert.That(inventorySystem.TryEquip(humanUid, coverUid, "helmetcover", silent: true), Is.True,
                "helmet cover did not go on over a helmet");
        });
    }

    [Test]
    public async Task SlotsTakeOnlyTheirOwnClothing()
    {
        var server = Pair.Server;
        var testMap = await Pair.CreateTestMap();
        var inventorySystem = server.System<InventorySystem>();

        await server.WaitAssertion(() =>
        {
            var origin = new EntityCoordinates(testMap.MapUid, 0, 0);
            var humanUid = SSpawnAtPosition(Human, origin);
            var armbandUid = SSpawnAtPosition(_armband, origin);
            Assert.That(inventorySystem.TryEquip(humanUid, armbandUid, "rightarmband", silent: true), Is.False,
                "a left armband went on the right arm");
            Assert.That(inventorySystem.TryEquip(humanUid, armbandUid, "leftarmband", silent: true), Is.True);
        });
    }
}
