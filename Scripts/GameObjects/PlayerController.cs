using Godot;
using System;
using System.Collections.Generic;
using System.Text;
using TheDemiurgesGame.Scripts.Definitions;
using TheDemiurgesGame.Scripts.Entities;
using TheDemiurgesGame.Scripts.Helpers;
using TheDemiurgesGame.Scripts.StaticData;

namespace TheDemiurgesGame.Scripts.GameObjects;

public partial class PlayerController : Node
{
    [Export]
    public PlayerDefinition Definition { get; set; } = PlayerDefinitions.Player1;
    public Player WhichPlayer { get; set; }

    public UnitObject? SelectedUnitObject { get; set; }
    public Unit? SelectedUnit { get; set; }

    [Export]
    public int Gold { get; set; }
    [Export]
    public int Karma { get; set; }

    private Camera2D MainCamera;
    private float CameraZoomFactor = 0.25f;

    public override void _Ready()
    {
        this.MainCamera = GetViewport().GetCamera2D();
        this.WhichPlayer = this.Definition.ToPlayer();
        base._Ready();
    }

    public override void _UnhandledInput(InputEvent e)
    {
        if (e is InputEventMouseButton mouseBtnEvent)
        {
            if (!mouseBtnEvent.Pressed) return;

            Vector2 worldPoint = this.MainCamera.GetGlobalMousePosition();
            GD.Print("Click on: " + worldPoint);

            if (mouseBtnEvent.ButtonIndex == MouseButton.Left)
            {
                // find unit
                var unit = WorldHelper.FindGameObjectAtPosition<UnitObject>(worldPoint, this.MainCamera.GetWorld2D().DirectSpaceState);
                if (unit is null) return;

                // check owner
                if (unit.WhichUnit.OwningPlayer != this.WhichPlayer) return;

                // clear old selection circle
                if (this.SelectedUnit is not null)
                {
                    this.SelectedUnitObject.IsSelected = false;
                    this.SelectedUnitObject.QueueRedraw();
                }

                GD.Print("Selected unit: " + unit.Name);

                // select unit
                this.SelectedUnitObject = unit;
                this.SelectedUnit = unit.WhichUnit;
                unit.IsSelected = true;
                unit.QueueRedraw();
            }
            else if (mouseBtnEvent.ButtonIndex == MouseButton.Right)
            {
                if (this.SelectedUnit is null) return;

                // find unit
                var targetUnit = WorldHelper.FindGameObjectAtPosition<UnitObject>(worldPoint, this.MainCamera.GetWorld2D().DirectSpaceState);
                if (targetUnit is not null)
                {
                    GD.Print("Target unit is not null");

                    // no issue self-to-self
                    if (this.SelectedUnit == targetUnit.WhichUnit) return;

                    GD.Print("Target unit is not self");

                    // if target - enemy
                    if (this.SelectedUnit.IsEnemyOf(targetUnit.WhichUnit))
                    {
                        GD.Print("Clicked on enemy");
                        // issue attack order
                        this.SelectedUnit.IssueTargetOrder(Orders.Attack(targetUnit.WhichUnit));
                        GD.Print("Issue attack: " + targetUnit.WhichUnit.Name);
                    }
                    return;
                }
                else
                {
                    GD.Print("Target unit is null");

                    // issue move order
                    this.SelectedUnit.IssuePointOrder(Orders.Move(worldPoint.X, worldPoint.Y));
                    this.SelectedUnitObject.IsMoving = true;
                    this.SelectedUnitObject.QueueRedraw();
                    GD.Print("Issue move to: " + worldPoint);
                    return;
                }
            }
            else if (mouseBtnEvent.ButtonIndex == MouseButton.WheelUp)
            {
                float factor = Math.Clamp(MainCamera.Zoom.X + CameraZoomFactor, 0.5f, 2f);
                GD.Print("Old camera zoom: " + MainCamera.Zoom);
                MainCamera.Zoom = new Vector2(factor, factor);
                GD.Print("New camera zoom: " + MainCamera.Zoom);
            }
            else if (mouseBtnEvent.ButtonIndex == MouseButton.WheelDown)
            {
                float factor = Math.Clamp(MainCamera.Zoom.X - CameraZoomFactor, 0.5f, 2f);
                GD.Print("Old camera zoom: " + MainCamera.Zoom);
                MainCamera.Zoom = new Vector2(factor, factor);
                GD.Print("New camera zoom: " + MainCamera.Zoom);
            }
        }
        
        base._UnhandledInput(e);
    }
}
