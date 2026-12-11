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

    public void Move(UnitObject unit)
    {
        if (unit.WhichUnit.CurrentOrder is PointOrder ptOrder && ptOrder.Name == "move")
        {
            Vector2 position = unit.GlobalPosition;
            Vector2 target = new(ptOrder.WorldTarget.X, ptOrder.WorldTarget.Y);
            unit.Velocity = position.DirectionTo(target) * unit.WhichUnit.BaseMoveSpeed;
            if (position.DistanceTo(target) > 10)
            {
                unit.MoveAndSlide();
            }
            else
            {
                unit.WhichUnit.CurrentOrder = Orders.Stop();
                unit.IsMoving = false;
            }
            unit.QueueRedraw();
        }
    }
}
