using Content.Shared.Construction;
using JetBrains.Annotations;
using Robust.Shared.Containers;

namespace Content.Shared._KS14.Battlefield14.Construction;

/// <summary>Resolves the tabletop console from the frame's installed circuit board.</summary>
[UsedImplicitly, DataDefinition]
public sealed partial class BF14TabletopBoardNodeEntity : IGraphNodeEntity
{
    [DataField(required: true)]
    public string Container = string.Empty;

    public string? GetId(EntityUid? uid, EntityUid? userUid, GraphNodeEntityArgs args)
    {
        if (uid == null)
            return null;

        var containers = args.EntityManager.EntitySysManager.GetEntitySystem<SharedContainerSystem>();
        if (!containers.TryGetContainer(uid.Value, Container, out var container) || container.ContainedEntities.Count == 0)
            return null;

        return args.EntityManager.TryGetComponent(container.ContainedEntities[0], out BF14TabletopBoardComponent? board)
            ? board.Prototype.Id
            : null;
    }
}
