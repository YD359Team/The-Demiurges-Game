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
    public bool IsSelected { get; set; }

    public override void _Ready()
    {
        if (this.Definition is HeroDefinition heroDef)
        {
            this.WhichUnit = heroDef.ToHero();
        }
        else
        {
            this.WhichUnit = Definition.ToUnit();
        }
        this.WhichUnit.OwningPlayer = Definition.OwningPlayer.ToPlayer();
    }

    public override void _Draw()
    {
        if (this.IsSelected)
        {
            DrawArc(Vector2.Zero, 40, 0, Mathf.Tau, 64, Colors.LimeGreen, 2.0f);
        }
    }
}
