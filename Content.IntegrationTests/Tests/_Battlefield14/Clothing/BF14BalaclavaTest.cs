using Content.IntegrationTests.Fixtures;
using Content.Shared.IdentityManagement.Components;
using Content.Shared.Inventory;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;

namespace Content.IntegrationTests.Tests._Battlefield14.Clothing;

[TestFixture]
public sealed class BF14BalaclavaTest : GameTest
{
    public override PoolSettings PoolSettings => PsDisconnected;

    [TestCase("BF14ClothingBalaclavaMilitary")]
    [TestCase("BF14ClothingBalaclavaMilitarySkull")]
    public async Task WornBalaclavaHidesIdentity(string prototype)
    {
        var map = await Pair.CreateTestMap();
        await Server.WaitAssertion(() =>
        {
            var coordinates = new MapCoordinates(0, 0, map.MapId);
            var wearer = SEntMan.SpawnEntity("MobHuman", coordinates);
            var balaclava = SEntMan.SpawnEntity(prototype, coordinates);
            var inventory = SEntMan.System<InventorySystem>();

            var before = new SeeIdentityAttemptEvent();
            SEntMan.EventBus.RaiseLocalEvent(wearer, before);
            Assert.That(before.Cancelled, Is.False);

            Assert.That(inventory.TryEquip(wearer, balaclava, "balaclava", silent: true));
            var covered = new SeeIdentityAttemptEvent();
            SEntMan.EventBus.RaiseLocalEvent(wearer, covered);
            Assert.That(covered.Cancelled, Is.True);

            Assert.That(inventory.TryUnequip(wearer, "balaclava", force: true));
            var uncovered = new SeeIdentityAttemptEvent();
            SEntMan.EventBus.RaiseLocalEvent(wearer, uncovered);
            Assert.That(uncovered.Cancelled, Is.False);
        });
    }
}
