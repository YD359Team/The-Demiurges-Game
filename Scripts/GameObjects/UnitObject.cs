using Godot;
using System;
using System.Collections.Generic;
using System.Text;
using TheDemiurgesGame.Scripts.Definitions;
using TheDemiurgesGame.Scripts.Entities;
using TheDemiurgesGame.Scripts.Enums;
using TheDemiurgesGame.Scripts.StaticData;

namespace TheDemiurgesGame.Scripts.GameObjects;

public partial class UnitObject : CharacterBody2D
{
    [Export]
    public UnitDefinition Definition { get; set; } = HeroDefinitions.TestHero();
    public Unit WhichUnit { get; set; }
    [Export]
    public PlayerDefinition OwningPlayerDefinition { get; set; } = PlayerDefinitions.Player1;
    public Player OwningPlayer;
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
        this.WhichUnit.OwningPlayer = this.OwningPlayerDefinition.ToPlayer();
    }

    public override void _Draw()
    {
        if (this.IsSelected)
        {
            DrawArc(Vector2.Zero, 100, 0, Mathf.Tau, 64, Colors.LimeGreen, 2.0f);
        }

        if (this.WhichUnit.CurrentOrder is not null)
        {
            if (this.WhichUnit.CurrentOrder is PointOrder ptOrder)
            {
                Vector2 worldTarget = new(
                        ptOrder.WorldTarget.X,
                        ptOrder.WorldTarget.Y
                    );

                Vector2 localTarget = ToLocal(worldTarget);

                DrawLine(
                    Vector2.Zero,
                    localTarget,
                    Colors.Yellow,
                    2.0f,
                    true
                );

                DrawCircle(
                    localTarget,
                    8,
                    Colors.Yellow
                );
            }
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        if (this.WhichUnit.CurrentOrder is PointOrder ptOrder && ptOrder.Name == "move")
        {
            Vector2 position = this.GlobalPosition;
            Vector2 target = new(ptOrder.WorldTarget.X, ptOrder.WorldTarget.Y);
            this.Velocity = position.DirectionTo(target) * this.WhichUnit.BaseMoveSpeed;
            if (position.DistanceTo(target) > 10)
            {
                this.MoveAndSlide();
            }
            else
            {
                this.WhichUnit.CurrentOrder = Orders.Stop();
            }
            this.QueueRedraw();
        }
    }
}
