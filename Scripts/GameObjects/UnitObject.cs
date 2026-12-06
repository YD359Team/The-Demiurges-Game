using Godot;
using System;
using System.Collections.Generic;
using System.Text;
using TheDemiurgesGame.Scripts.Entities;
using TheDemiurgesGame.Scripts.StaticData;

namespace TheDemiurgesGame.Scripts.GameObjects;

internal partial class UnitObject : CharacterBody2D
{
    public Unit WhichUnit { get; set; } = Heroes.TestHero;
}
