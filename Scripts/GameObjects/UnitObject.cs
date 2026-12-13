using Godot;
using System;
using System.Collections.Generic;
using System.Text;
using TheDemiurgesGame.Scripts.Definitions;
using TheDemiurgesGame.Scripts.Entities;
using TheDemiurgesGame.Scripts.Enums;
using TheDemiurgesGame.Scripts.StaticData;
using TheDemiurgesGame.Scripts.Systems;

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

    private TextureProgressBar ProgressBar;

    private float AttackCooldawn;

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
        this.WhichUnit.AttackAvailable = this.WhichUnit.CanIssueAttack;
        this.UpdateLocation();
        this.ProgressBar = GetParent().GetNode<TextureProgressBar>("PanelContainer/TextureProgressBar");
        UpdateHealthBar();
    }

    public override void _Process(double delta)
    {
        if (this.AttackCooldawn > 0)
        {
            this.AttackCooldawn -= (float)delta;
        }
        else
        {
            this.WhichUnit.AttackAvailable = true;
        }
    }

    public override void _Draw()
    {
        if (this.IsSelected)
        {
            DrawArc(Vector2.Zero, 100, 0, Mathf.Tau, 64, Colors.LimeGreen, 2.0f);
            DrawArc(Vector2.Zero, this.WhichUnit.AttackRange, 0, Mathf.Tau, 64, Colors.Red, 1f);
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
            else if (this.WhichUnit.CurrentOrder is TargetOrder targetOrder)
            {
                Vector2 worldTarget = new(
                        targetOrder.Target.Location.X,
                        targetOrder.Target.Location.Y
                    );

                Vector2 localTarget = ToLocal(worldTarget);

                DrawLine(
                    Vector2.Zero,
                    localTarget,
                    Colors.Yellow,
                    2.0f,
                    true
                );

                DrawArc(localTarget, 100, 0, Mathf.Tau, 64, Colors.Yellow, 2.0f);
            }
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        if (this.WhichUnit.CurrentOrder is PointOrder ptOrder)
        {
            if (MovementSystem.Instance.MoveTowards(this, ptOrder.WorldTarget, 25))
            {
                this.WhichUnit.IssueImmediateOrder(Orders.Stop());
            }
        }
        else if (this.WhichUnit.CurrentOrder is TargetOrder targetOrder)
        {
            if (MovementSystem.Instance.MoveTowards(this, targetOrder.Target.Location, this.WhichUnit.AttackRange))
            {
                if (this.WhichUnit.CanIssueAttack && this.WhichUnit.AttackAvailable)
                {
                    // try attacking
                    this.WhichUnit.AttackAvailable = false;
                    this.AttackCooldawn = this.WhichUnit.BaseAttackInterval;
                }
            }
        }
        UpdateLocation();
        this.QueueRedraw();
    }

    private void UpdateLocation()
    {
        this.WhichUnit.Location = new WorldPoint(
            this.GlobalPosition.X,
            this.GlobalPosition.Y
        );
    }

    private void UpdateHealthBar()
    {
        float onePercent = this.WhichUnit.MaxLife * 0.01f;
        this.ProgressBar.Value = this.WhichUnit.Life / onePercent;
    }
}
