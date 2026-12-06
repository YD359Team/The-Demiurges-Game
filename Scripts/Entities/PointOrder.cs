namespace TheDemiurgesGame.Scripts.Entities;

// point in world space
// e.g. move, cast blizzard ability
public class PointOrder : Order
{
    public WorldPoint WorldTarget { get; }

    public PointOrder(string name, WorldPoint worldPoint) : base(name)
    {
        this.WorldTarget = worldPoint;
    }
}
