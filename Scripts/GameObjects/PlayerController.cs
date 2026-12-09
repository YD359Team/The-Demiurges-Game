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

    private Camera2D MainCamera;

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
                // issue order
            }
        }
        base._UnhandledInput(e);
    }
}
