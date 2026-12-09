using Godot;
using System;
using System.Collections.Generic;
using System.Text;
using TheDemiurgesGame.Scripts.Definitions;
using TheDemiurgesGame.Scripts.Entities;

namespace TheDemiurgesGame.Scripts.GameObjects;

public partial class PlayerController : Node
{
    [Export]
    public PlayerDefinition Definition { get; set; }
    public Player WhichPlayer { get; set; }

    public Unit? SelectedUnit { get; set; }

    private Camera2D MainCamera;

    public override void _Ready()
    {
        this.MainCamera = GetTree().Root.GetNode<Camera2D>("Camera2D");
        this.WhichPlayer = this.Definition.ToPlayer();
        base._Ready();
    }

    public override void _UnhandledInput(InputEvent e)
    {
        if (e is InputEventMouseButton mouseBtnEvent)
        {
            Vector2 worldPoint = this.MainCamera.GetGlobalMousePosition();
            if (mouseBtnEvent.ButtonIndex == MouseButton.Left)
            {
                if (!mouseBtnEvent.Pressed) return;
                // find unit
                // check owner
                // select unit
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
