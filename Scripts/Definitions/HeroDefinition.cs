using Godot;
using TheDemiurgesGame.Scripts.Entities;
using TheDemiurgesGame.Scripts.Enums;

namespace TheDemiurgesGame.Scripts.Definitions;

[GlobalClass]
public partial class HeroDefinition : UnitDefinition
{
    [Export]
    public string PersonalName { get; set; }

    [Export]
    public int Level { get; set; }

    [Export]
    public PrimaryAttributes PrimaryAttribute { get; set; }
    [Export]
    public float Strength { get; set; }
    [Export]
    public float Agility { get; set; }
    [Export]
    public float Intelligence { get; set; }

    public Hero ToHero()
    {
        return new Hero()
        {
            Name = this.Name,
            BaseAttackDamage = this.BaseAttackDamage,
            AttackDiceSides = this.AttackDiceSides,
            AttackDiceCount = this.AttackDiceCount,
            AttackMode = this.AttackMode,
            BaseAttackInterval = this.BaseAttackInterval,
            AttackRange = this.AttackRange,
            AttackMissileSpeed = this.AttackMissileSpeed,
            AttackMissileTrajectory = this.AttackMissileTrajectory,
            BaseArmor = this.BaseArmor,
            BaseMagicResistance = this.BaseMagicResistance,
            BaseStatusResistance = this.BaseStatusResistance,
            BaseSlowResistance = this.BaseSlowResistance,
            BaseMoveSpeed = this.BaseMoveSpeed,
            TurnRate = this.TurnRate,
            FacingAngle = this.FacingAngle,
            MaxLife = this.MaxLife,
            Life = this.MaxLife,
            LifeRegeneration = this.LifeRegeneration,
            MaxMana = this.MaxMana,
            Mana = this.MaxMana,
            ManaRegeneration = this.ManaRegeneration,
            PersonalName = this.PersonalName,
            PrimaryAttribute = this.PrimaryAttribute,
            Strength = this.Strength,
            Agility = this.Agility,
            Intelligence = this.Intelligence,
            Level = this.Level
        };
    }
}
