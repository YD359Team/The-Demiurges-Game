using Godot;
using System;
using System.Collections.Generic;
using System.Text;
using TheDemiurgesGame.Scripts.Definitions;
using TheDemiurgesGame.Scripts.Entities;
using TheDemiurgesGame.Scripts.Enums;
using TheDemiurgesGame.Scripts.StaticData;

namespace TheDemiurgesGame.Scripts.GameObjects;

internal partial class UnitObject : CharacterBody2D
{
    [Export]
    public UnitDefinition Definition { get; set; } = HeroDefinitions.TestHero();
    public Unit WhichUnit { get; set; }

    public override void _Ready()
    {
        if (this.Definition is HeroDefinition heroDef)
        {
            this.WhichUnit = new Hero()
            {
                Name = Definition.Name,
                BaseAttackDamage = Definition.BaseAttackDamage,
                AttackDiceSides = Definition.AttackDiceSides,
                AttackDiceCount = Definition.AttackDiceCount,
                AttackMode = Definition.AttackMode,
                BaseAttackInterval = Definition.BaseAttackInterval,
                AttackRange = Definition.AttackRange,
                AttackMissileSpeed = Definition.AttackMissileSpeed,
                AttackMissileTrajectory = Definition.AttackMissileTrajectory,
                BaseArmor = Definition.BaseArmor,
                BaseMagicResistance = Definition.BaseMagicResistance,
                BaseStatusResistance = Definition.BaseStatusResistance,
                BaseSlowResistance = Definition.BaseSlowResistance,
                BaseMoveSpeed = Definition.BaseMoveSpeed,
                TurnRate = Definition.TurnRate,
                FacingAngle = Definition.FacingAngle,
                MaxLife = Definition.MaxLife,
                Life = Definition.MaxLife,
                LifeRegeneration = Definition.LifeRegeneration,
                MaxMana = Definition.MaxMana,
                Mana = Definition.MaxMana,
                ManaRegeneration = Definition.ManaRegeneration,
                PersonalName = heroDef.PersonalName,
                PrimaryAttribute = heroDef.PrimaryAttribute,
                Strength = heroDef.Strength,
                Agility = heroDef.Agility,
                Intelligence = heroDef.Intelligence,
                Level = heroDef.Level,
            };
        }
        else
        {
            this.WhichUnit = new Unit()
            {
                Name = Definition.Name,
                BaseAttackDamage = Definition.BaseAttackDamage,
                AttackDiceSides = Definition.AttackDiceSides,
                AttackDiceCount = Definition.AttackDiceCount,
                AttackMode = Definition.AttackMode,
                BaseAttackInterval = Definition.BaseAttackInterval,
                AttackRange = Definition.AttackRange,
                AttackMissileSpeed = Definition.AttackMissileSpeed,
                AttackMissileTrajectory = Definition.AttackMissileTrajectory,
                BaseArmor = Definition.BaseArmor,
                BaseMagicResistance = Definition.BaseMagicResistance,
                BaseStatusResistance = Definition.BaseStatusResistance,
                BaseSlowResistance = Definition.BaseSlowResistance,
                BaseMoveSpeed = Definition.BaseMoveSpeed,
                TurnRate = Definition.TurnRate,
                FacingAngle = Definition.FacingAngle,
                MaxLife = Definition.MaxLife,
                Life = Definition.MaxLife,
                LifeRegeneration = Definition.LifeRegeneration,
                MaxMana = Definition.MaxMana,
                Mana = Definition.MaxMana, 
                ManaRegeneration = Definition.ManaRegeneration
            };
        }
    }
}
