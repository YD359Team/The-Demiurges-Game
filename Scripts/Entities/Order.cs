using Godot;
using System;

// all game entities with uniq id (player, order, region, item, unit, hero, destructible, etc)
public class GameHandle
{
    // autoincrement
    public int Id { get; set; }
}

public class Order : GameHandle
{
    public string Name { get; set; }
}

// e.g. stop, cast stomp ability
public class ImmediateOrder : Order
{

}

// e.g. move, cast blizzard ability
public class PointOrder : Order
{

}

// e.g. attack, pickup item, cast fireball
public class TargetOrder : Order
{

}
