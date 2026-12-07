using Godot;
using System;
using System.Collections.Generic;
using System.Text;
using TheDemiurgesGame.Scripts.Enums;

namespace TheDemiurgesGame.Scripts.Definitions;

public partial class UnitDefinition : Resource
{
    public string Name { get; set; }

    public float BaseAttackDamage { get; set; }
    public int AttackDiceSides { get; set; }
    public int AttackDiceCount { get; set; }
    public float BaseAttackInterval { get; set; }
    public AttackModes AttackMode { get; set; }
    public float AttackRange { get; set; }
    public float AttackMissileSpeed { get; set; }
    public float AttackMissileTrajectory { get; set; }

    public float BaseArmor { get; set; }
    public float BaseMagicResistance { get; set; }
    public float BaseStatusResistance { get; set; }
    public float BaseSlowResistance { get; set; }

    public float MaxLife { get; set; }
    public float LifeRegeneration { get; set; }
    public float MaxMana { get; set; }
    public float ManaRegeneration { get; set; }

    public float BaseMoveSpeed { get; set; }
    public float TurnRate { get; set; }
    public float FacingAngle { get; set; }
}
