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

    public override void _Input(InputEvent e)
    {
        if (e is InputEventMouseButton mouseBtnEvent)
        {
            Vector2 worldPoint = mouseBtnEvent.GlobalPosition;
            if (mouseBtnEvent.ButtonIndex == MouseButton.Left)
            {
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
        base._Input(e);
    }
}
