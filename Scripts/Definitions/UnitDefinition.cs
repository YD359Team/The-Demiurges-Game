using Godot;
using System;
using System.Collections.Generic;
using System.Text;
using TheDemiurgesGame.Scripts.Entities;
using TheDemiurgesGame.Scripts.Enums;

namespace TheDemiurgesGame.Scripts.Definitions;

[GlobalClass]
public partial class UnitDefinition : Resource
{
    [Export]
    public string Name { get; set; }

    [Export]
    public float BaseAttackDamage { get; set; }
    [Export]
    public int AttackDiceSides { get; set; }
    [Export]
    public int AttackDiceCount { get; set; }
    [Export]
    public float BaseAttackInterval { get; set; }
    [Export]
    public AttackModes AttackMode { get; set; }
    [Export]
    public float AttackRange { get; set; }
    [Export]
    public float AttackMissileSpeed { get; set; }
    [Export]
    public float AttackMissileTrajectory { get; set; }

    [Export]
    public float BaseArmor { get; set; }
    [Export]
    public float BaseMagicResistance { get; set; }
    [Export]
    public float BaseStatusResistance { get; set; }
    [Export]
    public float BaseSlowResistance { get; set; }

    [Export]
    public float MaxLife { get; set; }
    [Export]
    public float LifeRegeneration { get; set; }
    [Export]
    public float MaxMana { get; set; }
    [Export]
    public float ManaRegeneration { get; set; }

    [Export]
    public float BaseMoveSpeed { get; set; }
    [Export]
    public float TurnRate { get; set; }
    [Export]
    public float FacingAngle { get; set; }

    public UnitDefinition()
    {
        this.ResourceLocalToScene = true;
    }

    public Unit ToUnit()
    {
        return new Unit()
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
            ManaRegeneration = this.ManaRegeneration
        };
    }
}