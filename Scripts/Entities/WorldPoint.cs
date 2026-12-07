namespace TheDemiurgesGame.Scripts.Entities;

// point in world space
public readonly struct WorldPoint
{
    public readonly float X { get; }
    public readonly float Y { get; }

    public WorldPoint(float x, float y)
    {
        this.X = x;
        this.Y = y;
    }
}