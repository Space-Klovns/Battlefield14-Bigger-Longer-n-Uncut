namespace Content.Shared._ES.Weapons.Ranged.Attachments;

/// <summary>Adjusts a gun's wield bonuses before they are applied to its gun modifiers.</summary>
[ByRefEvent]
public record struct ESGunWieldModifiersEvent(Angle MinAngle, Angle MaxAngle, Angle AngleDecay, Angle AngleIncrease);
