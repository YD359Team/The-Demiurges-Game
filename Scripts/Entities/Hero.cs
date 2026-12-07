using TheDemiurgesGame.Scripts.Enums;

namespace TheDemiurgesGame.Scripts.Entities;

// point in world space
// rectangle in world space

public class Hero : Unit
{
    // e.g. Ivan
    public string PersonalName { get; set; }

    public int Level { get; set; }
    public int Experience { get; set; }

    public PrimaryAttributes PrimaryAttribute { get; set; }
    public float Strength { get; set; }
    public float Agility { get; set; }
    public float Intelligence { get; set; }
}
