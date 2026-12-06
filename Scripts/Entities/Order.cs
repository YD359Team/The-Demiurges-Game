namespace TheDemiurgesGame.Scripts.Entities;

public abstract class Order : GameHandle
{
    // e.g. attack, move, stop
    public string Name { get; }

    public Order(string name)
    {
        this.Name = name;
    }
}