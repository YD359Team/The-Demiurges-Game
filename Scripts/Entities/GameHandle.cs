namespace TheDemiurgesGame.Scripts.Entities;

// point in world space
// rectangle in world space

// all game entities with uniq id (player, order, region, item, unit, hero, destructible, etc)
public class GameHandle
{
    public static int NextHandle { get; private set; } = 1;

    // autoincrement
    public int Id { get; }

    public GameHandle()
    {
        this.Id = NextHandle;
        NextHandle++;
    }
}
