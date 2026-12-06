namespace TheDemiurgesGame.Scripts.Entities;

// point in world space
// rectangle in world space
public readonly struct WorldRegion
{
    public readonly float X { get; }
    public readonly float Y { get; }
    public readonly float Width { get; }
    public readonly float Height { get; }

    public WorldRegion(float x, float y, float width, float height)
    {
        this.X = x;
        this.Y = y;
        this.Width = width;
        this.Height = height;
    }
}
