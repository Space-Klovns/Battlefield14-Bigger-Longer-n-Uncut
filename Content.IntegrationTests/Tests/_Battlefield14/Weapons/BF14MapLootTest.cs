using System.Collections.Generic;
using System.Linq;
using Content.IntegrationTests.Fixtures;
using Content.Server.Spawners.Components;
using Robust.Shared.GameObjects;

namespace Content.IntegrationTests.Tests._Battlefield14.Weapons;

[TestFixture]
public sealed class BF14MapLootTest : GameTest
{
    public override PoolSettings PoolSettings => PsDisconnected;

    [Test]
    public async Task RestoredMarkersSpawnTheirSelectedLoot()
    {
        var map = await Pair.CreateTestMap();
        await Server.WaitAssertion(() =>
        {
            foreach (var markerId in new[]
                     {
                         "RandomWeaponMapMidTierNATO", "RandomWeaponMapHighTierNATO",
                         "RandomAmmoMapLowTierNATO", "RandomAmmoMapMidTierNATO", "RandomAmmoMapHighTierNATO",
                         "RandomWeaponMapMidTierUS", "RandomWeaponMapHighTierUS",
                         "RandomAmmoMapLowTierUS", "RandomAmmoMapMidTierUS", "RandomAmmoMapHighTierUS",
                         "RandomWeaponMapMidTieDE", "RandomWeaponMapHighTierDE",
                         "RandomAmmoMapLowTierDE", "RandomAmmoMapMidTierDE", "RandomAmmoMapHighTierDE",
                         "RandomWeaponMapMidTierRU", "RandomWeaponMapHighTierRU",
                         "RandomAmmoMapLowTierRU", "RandomAmmoMapMidTierRU", "RandomAmmoMapHighTierRU",
                         "RandomGearMapMidTierUNI", "RandomGearMapHighTierUNI",
                     })
            {
                var before = SEntMan.EntityQuery<MetaDataComponent>()
                    .Where(meta => meta.EntityPrototype != null)
                    .GroupBy(meta => meta.EntityPrototype!.ID)
                    .ToDictionary(group => group.Key, group => group.Count());
                var marker = SEntMan.SpawnEntity(markerId, map.GridCoords);
                var spawner = SComp<RandomSpawnerComponent>(marker);
                Assert.That(spawner.Chance, Is.EqualTo(1), markerId);
                Assert.That(spawner.Offset, Is.EqualTo(0.3f), markerId);
                var after = SEntMan.EntityQuery<MetaDataComponent>()
                    .Where(meta => meta.EntityPrototype != null)
                    .GroupBy(meta => meta.EntityPrototype!.ID)
                    .ToDictionary(group => group.Key, group => group.Count());
                Assert.That(spawner.Prototypes.Any(id => after.GetValueOrDefault(id.Id) > before.GetValueOrDefault(id.Id)), Is.True, markerId);
            }
        });
    }
}
