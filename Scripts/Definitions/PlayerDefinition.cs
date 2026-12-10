using Godot;
using System;
using System.Collections.Generic;
using TheDemiurgesGame.Scripts.Entities;
using TheDemiurgesGame.Scripts.Enums;
using TheDemiurgesGame.Scripts.StaticData;

namespace TheDemiurgesGame.Scripts.Definitions;

[GlobalClass]
public partial class PlayerDefinition : Resource
{
    [Export]
    public int PlayerId { get; set; }
    [Export]
    public PlayerColors Color { get; set; }

    public PlayerDefinition()
    {
        this.ResourceLocalToScene = true;
    }

    public Player ToPlayer()
    {
        if (Players.TryGetByPlayerId(this.PlayerId, out Player player))
        {
            if (this.Color != player.Color) 
                throw new InvalidOperationException("Player.Color is different from what’s in the dictionary");
            return player;
        }
        Player newPlayer = new Player(this.PlayerId, this.Color);
        Players.AddPlayer(newPlayer);
        return newPlayer;
    }
}
