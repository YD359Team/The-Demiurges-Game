namespace TheDemiurgesGame.Scripts.Entities;

// point in world space
// rectangle in world space

public class DamageableWidget : Widget
{
    public float MaxLife { get; set; }
    public float Life { get; set; }
    public float LifeRegeneration { get; set; }
    public bool IsAlive => this.Life > 0;
}
