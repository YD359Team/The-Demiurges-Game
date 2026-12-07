using Godot;
using System;
using System.Collections.Generic;
using System.Text;
using TheDemiurgesGame.Scripts.Definitions;
using TheDemiurgesGame.Scripts.Entities;
using TheDemiurgesGame.Scripts.StaticData;

namespace TheDemiurgesGame.Scripts.GameObjects;

internal partial class UnitObject : CharacterBody2D
{
    [Export]
    public UnitDefinition Definition { get; set; } = HeroDefinitions.TestHero();
    public Unit WhichUnit { get; set; }

    public UnitObject()
    {
        this.WhichUnit = new Unit()
        {
            Name = Definition.Name,
            BaseAttackDamage = Definition.BaseAttackDamage,
            MaxLife = Definition.MaxLife,
            Life = Definition.MaxLife,
            MaxMana = Definition.MaxMana,
            Mana = Definition.MaxMana,
        };
    }
}
