#nullable enable
using Content.IntegrationTests.Fixtures;
using Content.Client.Movement.Components;
using Content.Shared._ES.Weapons.Ranged.Attachments;
using Content.Shared._ES.Weapons.Ranged.Attachments.Components;
using Content.Shared._KS14.Weapons.LaserPointer;
using Content.Shared.Hands.EntitySystems;
using Content.Shared.Item.ItemToggle.Components;
using Content.Shared.Weapons.Ranged.Components;
using Content.Shared.Weapons.Melee;
using Content.Shared.Weapons.Melee.Components;
using Content.Shared.Wieldable;
using Robust.Shared.Audio;
using Robust.Shared.Containers;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;
using Robust.Shared.Utility;

namespace Content.IntegrationTests.Tests._Battlefield14.Weapons;

/// <summary>
///     ES gun attachments as Battlefield14 uses them: a suppressor fits only its own slot and swaps the gunshot sound
///         while it is on.
/// </summary>
[TestFixture]
[TestOf(typeof(ESSharedGunAttachmentsSystem))]
public sealed class BF14GunAttachmentTest : GameTest
{
    public override PoolSettings PoolSettings => new() { Connected = true };

    [TestPrototypes]
    private const string Prototypes = @"
- type: Tag
  id: BF14TestSuppressor

- type: entity
  parent: WeaponPistolMk58
  id: BF14TestAttachablePistol
  components:
  - type: ESAttachableGun
    slots:
    - name: es-gun-attachments-slot-name-barrel
      containerId: attachment_barrel
      whitelist:
        tags:
        - BF14TestSuppressor

- type: entity
  id: BF14TestSuppressor
  components:
  - type: Item
  - type: Tag
    tags:
    - BF14TestSuppressor
  - type: ESGunAttachment
  - type: ESGunSoundAttachment
    sound: /Audio/Weapons/Guns/Gunshots/silenced.ogg

- type: entity
  id: BF14TestWrongAttachment
  components:
  - type: Item
  - type: ESGunAttachment

- type: entity
  parent: BF14TestAttachablePistol
  id: BF14TestWieldedPistol
  components:
  - type: Wieldable
    wielded: true
  - type: GunWieldBonus
    minAngle: -4
    maxAngle: -8
    angleIncrease: -1
    angleDecay: 2
  - type: Gun
    minAngle: 10
    maxAngle: 40
    angleIncrease: 4
    angleDecay: 12

- type: entity
  id: BF14TestRecoilAttachment
  components:
  - type: Item
  - type: Tag
    tags:
    - BF14TestSuppressor
  - type: ESGunAttachment
  - type: ESGunRecoilAttachment
    recoilRecoveryModifier: 0.5
    recoilIncreaseModifier: 0.5
    minSpreadModifier: 0.5
    maxSpreadModifier: 0.5
  - type: ESGunWieldRecoilAttachment
    wieldRecoilRecoveryModifier: 2
    wieldRecoilIncreaseModifier: 2
    wieldMinSpreadModifier: 2
    wieldMaxSpreadModifier: 2

- type: entity
  parent: BF14TestAttachablePistol
  id: BF14TestComponentPistol
  components:
  - type: ItemToggle
    onUse: true
  - type: ESAttachableGun
    slots:
    - name: es-gun-attachments-slot-name-barrel
      containerId: attachment_barrel
      whitelist:
        tags: [ BF14TestSuppressor ]
    - name: es-gun-attachments-slot-name-grip
      containerId: attachment_grip
      whitelist:
        tags: [ BF14TestSuppressor ]

- type: entity
  id: BF14TestComponentAttachmentA
  components:
  - type: Item
  - type: Tag
    tags: [ BF14TestSuppressor ]
  - type: ESGunAttachment
  - type: ESGunComponentAttachment
    component:
    - type: ItemToggle
      onUse: false

- type: entity
  parent: BF14TestComponentAttachmentA
  id: BF14TestComponentAttachmentB
  components:
  - type: ESGunComponentAttachment
    component:
    - type: ItemToggle
      onUse: true
";

    private readonly EntProtoId _pistol = "BF14TestAttachablePistol";
    private readonly EntProtoId _suppressor = "BF14TestSuppressor";
    private readonly EntProtoId _wrongAttachment = "BF14TestWrongAttachment";
    private static readonly ResPath SuppressedSound = new("/Audio/Weapons/Guns/Gunshots/silenced.ogg");

    [Test]
    public async Task AKBayonetAddsAndRemovesMeleeAttack()
    {
        var server = Pair.Server;
        var testMap = await Pair.CreateTestMap();
        var attachments = server.System<ESSharedGunAttachmentsSystem>();
        var containers = server.System<SharedContainerSystem>();

        await server.WaitAssertion(() =>
        {
            var origin = new EntityCoordinates(testMap.MapUid, 0, 0);
            var gun = SSpawnAtPosition("BF14WeaponRifleRUAKS74", origin);
            var bayonet = SSpawnAtPosition("FHKnife6h4", origin);
            var attachable = SEntMan.GetComponent<ESAttachableGunComponent>(gun);
            var slot = attachable.Slots[0];
            var hadAltFire = SEntMan.HasComponent<AltFireMeleeComponent>(gun);
            var hadMelee = SEntMan.HasComponent<MeleeWeaponComponent>(gun);

            Assert.That(attachments.TryInsertAttachment((gun, attachable), bayonet, slot), Is.True);
            Assert.That(SEntMan.HasComponent<AltFireMeleeComponent>(gun), Is.True);
            Assert.That(SEntMan.HasComponent<MeleeWeaponComponent>(gun), Is.True);
            containers.Remove(bayonet, containers.GetContainer(gun, slot.ContainerId));
            Assert.That(SEntMan.HasComponent<AltFireMeleeComponent>(gun), Is.EqualTo(hadAltFire));
            Assert.That(SEntMan.HasComponent<MeleeWeaponComponent>(gun), Is.EqualTo(hadMelee));
        });
    }

    [Test]
    public async Task LaserGripProjectsWhileWieldedAndStopsWhenRemoved()
    {
        var server = Pair.Server;
        var client = Pair.Client;
        var testMap = await Pair.CreateTestMap();
        var attachments = server.System<ESSharedGunAttachmentsSystem>();
        var containers = server.System<SharedContainerSystem>();
        var hands = server.System<SharedHandsSystem>();
        var wielding = server.System<SharedWieldableSystem>();
        EntityUid gunUid = default;
        EntityUid attachmentUid = default;

        await server.WaitAssertion(() =>
        {
            var origin = new EntityCoordinates(testMap.MapUid, 0, 0);
            var user = SSpawnAtPosition("MobHuman", origin);
            gunUid = SSpawnAtPosition("WeaponRifleIroh", origin);
            attachmentUid = SSpawnAtPosition("GunAttachmentGripErebusLAM", origin);
            var attachable = SEntMan.GetComponent<ESAttachableGunComponent>(gunUid);
            Assert.That(attachments.TryInsertAttachment((gunUid, attachable), attachmentUid, attachable.Slots[1]), Is.True);
            Assert.That(hands.TryPickupAnyHand(user, gunUid), Is.True);
            Assert.That(wielding.TryWield(gunUid, user), Is.True);
        });
        await Pair.RunTicksSync(40);

        var clientGun = ToClientUid(gunUid);
        await server.WaitAssertion(() =>
            Assert.That(SEntMan.GetComponent<LaserPointerComponent>(gunUid).BeamVisible, Is.True));
        await client.WaitAssertion(() =>
            Assert.That(CEntMan.GetComponent<LaserPointerComponent>(clientGun).BeamVisible, Is.True));

        await server.WaitPost(() =>
        {
            var attachable = SEntMan.GetComponent<ESAttachableGunComponent>(gunUid);
            containers.Remove(attachmentUid, containers.GetContainer(gunUid, attachable.Slots[1].ContainerId));
        });
        await Pair.RunTicksSync(5);
        await client.WaitAssertion(() =>
            Assert.That(CEntMan.HasComponent<LaserPointerComponent>(clientGun), Is.False));
    }

    [Test]
    public async Task ScopeAttachmentSettingsReachClientAndDetach()
    {
        var server = Pair.Server;
        var client = Pair.Client;
        var testMap = await Pair.CreateTestMap();
        var attachments = server.System<ESSharedGunAttachmentsSystem>();
        var containers = server.System<SharedContainerSystem>();
        EntityUid gunUid = default;
        EntityUid attachmentUid = default;

        await server.WaitAssertion(() =>
        {
            var origin = new EntityCoordinates(testMap.MapUid, 0, 0);
            gunUid = SSpawnAtPosition("WeaponRifleIroh", origin);
            attachmentUid = SSpawnAtPosition("GunAttachmentOpticErebus2x", origin);
            var attachable = SEntMan.GetComponent<ESAttachableGunComponent>(gunUid);
            Assert.That(attachments.TryInsertAttachment((gunUid, attachable), attachmentUid, attachable.Slots[2]), Is.True);
        });
        await Pair.RunTicksSync(5);

        var clientGun = ToClientUid(gunUid);
        await client.WaitAssertion(() =>
            Assert.That(CEntMan.GetComponent<EyeCursorOffsetComponent>(clientGun).MaxOffset, Is.EqualTo(1).Within(0.001),
                "the client's scope did not receive the attachment's prototype settings"));

        await server.WaitPost(() =>
        {
            var attachable = SEntMan.GetComponent<ESAttachableGunComponent>(gunUid);
            containers.Remove(attachmentUid, containers.GetContainer(gunUid, attachable.Slots[2].ContainerId));
        });
        await Pair.RunTicksSync(5);
        await client.WaitAssertion(() =>
            Assert.That(CEntMan.HasComponent<EyeCursorOffsetComponent>(clientGun), Is.False,
                "the client's scope component remained after detaching"));
    }

    [Test]
    public async Task ComponentAttachmentsRestorePreviousProvidersAndOriginals()
    {
        var server = Pair.Server;
        var testMap = await Pair.CreateTestMap();
        var attachments = server.System<ESSharedGunAttachmentsSystem>();
        var containers = server.System<SharedContainerSystem>();

        await server.WaitAssertion(() =>
        {
            var origin = new EntityCoordinates(testMap.MapUid, 0, 0);
            var gunUid = SSpawnAtPosition("BF14TestComponentPistol", origin);
            var attachable = SEntMan.GetComponent<ESAttachableGunComponent>(gunUid);
            var first = SSpawnAtPosition("BF14TestComponentAttachmentA", origin);
            var second = SSpawnAtPosition("BF14TestComponentAttachmentB", origin);

            Assert.That(attachments.TryInsertAttachment((gunUid, attachable), first, attachable.Slots[0]), Is.True);
            Assert.That(SEntMan.GetComponent<ItemToggleComponent>(gunUid).OnUse, Is.False);
            Assert.That(attachments.TryInsertAttachment((gunUid, attachable), second, attachable.Slots[1]), Is.True);
            Assert.That(SEntMan.GetComponent<ItemToggleComponent>(gunUid).OnUse, Is.True);

            containers.Remove(second, containers.GetContainer(gunUid, attachable.Slots[1].ContainerId));
            Assert.That(SEntMan.GetComponent<ItemToggleComponent>(gunUid).OnUse, Is.False);
            containers.Remove(first, containers.GetContainer(gunUid, attachable.Slots[0].ContainerId));
            Assert.That(SEntMan.GetComponent<ItemToggleComponent>(gunUid).OnUse, Is.True);
        });
    }

    [Test]
    public async Task RecoilAttachmentModifiesBaseAndWieldBonusSeparately()
    {
        var server = Pair.Server;
        var testMap = await Pair.CreateTestMap();
        var attachments = server.System<ESSharedGunAttachmentsSystem>();
        var containers = server.System<SharedContainerSystem>();

        await server.WaitAssertion(() =>
        {
            var origin = new EntityCoordinates(testMap.MapUid, 0, 0);
            var gunUid = SSpawnAtPosition("BF14TestWieldedPistol", origin);
            var gun = SEntMan.GetComponent<GunComponent>(gunUid);
            var attachable = SEntMan.GetComponent<ESAttachableGunComponent>(gunUid);
            var slot = attachable.Slots[0];
            var attachment = SSpawnAtPosition("BF14TestRecoilAttachment", origin);

            Assert.That(attachments.TryInsertAttachment((gunUid, attachable), attachment, slot), Is.True);
            Assert.That(gun.MinAngleModified.Degrees, Is.EqualTo(0).Within(0.001), "wielding must not produce negative spread");
            Assert.That(gun.MaxAngleModified.Degrees, Is.EqualTo(4).Within(0.001));
            Assert.That(gun.AngleIncreaseModified.Degrees, Is.EqualTo(0).Within(0.001));
            Assert.That(gun.AngleDecayModified.Degrees, Is.EqualTo(10).Within(0.001));

            containers.Remove(attachment, containers.GetContainer(gunUid, slot.ContainerId));
            Assert.That(gun.MinAngleModified.Degrees, Is.EqualTo(6).Within(0.001));
            Assert.That(gun.MaxAngleModified.Degrees, Is.EqualTo(32).Within(0.001));
            Assert.That(gun.AngleIncreaseModified.Degrees, Is.EqualTo(3).Within(0.001));
            Assert.That(gun.AngleDecayModified.Degrees, Is.EqualTo(14).Within(0.001));
        });
    }

    [Test]
    public async Task SuppressorSwapsTheGunshotWhileFitted()
    {
        var server = Pair.Server;
        var testMap = await Pair.CreateTestMap();
        var attachmentsSystem = server.System<ESSharedGunAttachmentsSystem>();
        var containerSystem = server.System<SharedContainerSystem>();

        await server.WaitAssertion(() =>
        {
            var origin = new EntityCoordinates(testMap.MapUid, 0, 0);
            var pistolUid = SSpawnAtPosition(_pistol, origin);
            var gunComponent = SEntMan.GetComponent<GunComponent>(pistolUid);
            var attachableComponent = SEntMan.GetComponent<ESAttachableGunComponent>(pistolUid);
            var slot = attachableComponent.Slots[0];
            var originalSound = gunComponent.SoundGunshotModified;

            Assert.That(attachmentsSystem.TryInsertAttachment((pistolUid, attachableComponent), SSpawnAtPosition(_wrongAttachment, origin), slot),
                Is.False,
                "an attachment the slot does not whitelist went on");

            var suppressorUid = SSpawnAtPosition(_suppressor, origin);
            Assert.That(attachmentsSystem.TryInsertAttachment((pistolUid, attachableComponent), suppressorUid, slot), Is.True,
                "the suppressor did not go on");
            Assert.That(gunComponent.SoundGunshotModified, Is.TypeOf<SoundPathSpecifier>()
                    .And.Property(nameof(SoundPathSpecifier.Path)).EqualTo(SuppressedSound),
                "the suppressor did not change the gunshot");

            containerSystem.Remove(suppressorUid, containerSystem.GetContainer(pistolUid, slot.ContainerId));
            Assert.That(gunComponent.SoundGunshotModified, Is.EqualTo(originalSound),
                "the gunshot stayed suppressed after the suppressor came off");
        });
    }
}
