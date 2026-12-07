using TheDemiurgesGame.Scripts.Enums;

namespace TheDemiurgesGame.Scripts.Definitions;

public partial class HeroDefinition : UnitDefinition
{
    public string PersonalName { get; set; }

    public int Level { get; set; }

    public PrimaryAttributes PrimaryAttribute;
    public float Strength { get; set; }
    public float Agility { get; set; }
    public float Intelligence { get; set; }
}
