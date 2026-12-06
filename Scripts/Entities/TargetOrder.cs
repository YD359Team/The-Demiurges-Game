namespace TheDemiurgesGame.Scripts.Entities;

// point in world space
// e.g. attack, pickup item, cast fireball
public class TargetOrder : Order
{
    public Widget Target { get; }

    public TargetOrder(string name, Widget target) : base(name)
    {
        this.Target = target;
    }
}