using Godot;
using TheDemiurgesGame.Scripts.Enums;

namespace TheDemiurgesGame.Scripts.Definitions;

[GlobalClass]
public partial class PlayerDefinition : Resource
{
    [Export]
    public int PlayerId { get; set; }
    [Export]
    public PlayerColors Color { get; set; }
}
