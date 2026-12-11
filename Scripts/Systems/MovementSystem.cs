using Godot;
using System;
using System.Collections.Generic;
using System.Text;
using TheDemiurgesGame.Scripts.Entities;
using TheDemiurgesGame.Scripts.GameObjects;
using TheDemiurgesGame.Scripts.StaticData;

namespace TheDemiurgesGame.Scripts.Systems;

public class MovementSystem
{
    public static readonly MovementSystem Instance = new MovementSystem();

    private MovementSystem()
    {

    }

    public bool MoveTowards(
        UnitObject unit,
        WorldPoint target,
        float stoppingDistance)
    {
        Vector2 position = unit.GlobalPosition;
        Vector2 destination = new(target.X, target.Y);

        float distance = position.DistanceTo(destination);

        if (distance <= stoppingDistance)
        {
            unit.Velocity = Vector2.Zero;
            return true;
        }

        Vector2 direction = position.DirectionTo(destination);

        unit.Velocity = direction * unit.WhichUnit.BaseMoveSpeed;
        unit.MoveAndSlide();

        return false;
    }
}
