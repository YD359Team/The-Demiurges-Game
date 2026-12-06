namespace TheDemiurgesGame.Scripts.Entities;

// point in world space
// rectangle in world space

// e.g. unit, item, destructible
public class Widget : GameHandle
{
    // e.g. Green tree, Footman, Blade
    public string Name { get; set; }
    public WorldPoint Location { get; set; }
}
