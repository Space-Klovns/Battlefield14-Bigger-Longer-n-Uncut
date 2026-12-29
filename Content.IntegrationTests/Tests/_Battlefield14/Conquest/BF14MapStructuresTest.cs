using Content.IntegrationTests.Fixtures;
using Content.Server.Construction;
using Content.Server.Construction.Components;
using Content.Shared._KS14.Battlefield14.Construction;
using Content.Shared.Construction.Components;
using Robust.Shared.Containers;
using Robust.Shared.GameObjects;

namespace Content.IntegrationTests.Tests._Battlefield14.Conquest;

[TestFixture]
public sealed class BF14MapStructuresTest : GameTest
{
    public override PoolSettings PoolSettings => PsDisconnected;

    [Test]
    public async Task TabletopFrameBuildsTheBoardsTabletopConsole()
    {
        var map = await Pair.CreateTestMap();
        await Server.WaitAssertion(() =>
        {
            var frame = SEntMan.SpawnEntity("ComputerTabletopFrame", map.GridCoords);
            var board = SEntMan.SpawnEntity("MedicalRecordsComputerCircuitboard", map.GridCoords);
            Assert.That(SEntMan.HasComponent<ComputerBoardComponent>(board), Is.True, "the ordinary board behavior must remain");
            Assert.That(SEntMan.HasComponent<BF14TabletopBoardComponent>(board), Is.True, "the tabletop mapping must merge onto the board");

            var containers = SEntMan.System<SharedContainerSystem>();
            var boardSlot = containers.EnsureContainer<Container>(frame, "board");
            Assert.That(containers.Insert(board, boardSlot), Is.True);
            Assert.That(SEntMan.System<ConstructionSystem>().ChangeNode(frame, null, "tabletop computer", false, null), Is.True);

            var found = false;
            var query = SEntMan.EntityQueryEnumerator<MetaDataComponent>();
            while (query.MoveNext(out var uid, out var metadata))
            {
                if (metadata.EntityPrototype?.ID != "ComputerTabletopMedicalRecords")
                    continue;

                found = true;
                Assert.That(SComp<ConstructionComponent>(uid).Graph.Id, Is.EqualTo("ComputerTabletop"));
                Assert.That(containers.TryGetContainer(uid, "board", out var transferred), Is.True);
                Assert.That(transferred.ContainedEntities, Does.Contain(board));
            }
            Assert.That(found, Is.True, "the frame should become the tabletop console selected by its board");
        });
    }

}
