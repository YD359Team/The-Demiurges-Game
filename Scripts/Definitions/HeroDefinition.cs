using Godot;
using TheDemiurgesGame.Scripts.Enums;

namespace TheDemiurgesGame.Scripts.Definitions;

[GlobalClass]
public partial class HeroDefinition : UnitDefinition
{
    [Export]
    public string PersonalName { get; set; }

    [Export]
    public int Level { get; set; }

    [Export]
    public PrimaryAttributes PrimaryAttribute { get; set; }
    [Export]
    public float Strength { get; set; }
    [Export]
    public float Agility { get; set; }
    [Export]
    public float Intelligence { get; set; }
}
