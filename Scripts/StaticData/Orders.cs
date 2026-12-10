using TheDemiurgesGame.Scripts.Entities;

namespace TheDemiurgesGame.Scripts.StaticData;

public static class Orders
{
    public static ImmediateOrder Stop() => new ImmediateOrder("stop");

    public static PointOrder Move(float x, float y) => new PointOrder("move", new(x, y));

    public static TargetOrder Attack(Unit target) => new TargetOrder("attack", target);
}