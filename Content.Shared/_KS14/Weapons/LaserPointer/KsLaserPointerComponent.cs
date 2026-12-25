using System.Numerics;
using Content.Shared.Physics;
using Robust.Shared.Audio;
using Robust.Shared.GameStates;
using Robust.Shared.Physics.Dynamics;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom;
using Robust.Shared.Timing;

namespace Content.Shared._KS14.Weapons.LaserPointer;

/// <summary>Projects a visible aiming line while its gun is wielded.</summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
[Access(typeof(KsSharedLaserPointerSystem))]
public sealed partial class LaserPointerComponent : Component
{
    [DataField] public SoundSpecifier? Sound = new SoundPathSpecifier("/Audio/_Goobstation/Weapons/Effects/laserpointer.ogg");
    [DataField(customTypeSerializer: typeof(FlagSerializer<CollisionMask>))]
    public int CollisionMask = (int) CollisionGroup.BulletImpassable;
    [DataField] public Color TargetedColor = Color.Green;
    [DataField] public Color DefaultColor = Color.Red;
    [DataField] public TimeSpan MaxDelayBetweenNetworkEvents = TimeSpan.FromSeconds(0.5);

    [AutoNetworkedField] public bool BeamVisible;
    [AutoNetworkedField] public Vector2 BeamStart;
    [AutoNetworkedField] public Vector2 BeamEnd;
    [AutoNetworkedField] public Color BeamColor = Color.Red;

    public TimeSpan LastNetworkEventTime;
    public GameTick? LastAimTick;
}
