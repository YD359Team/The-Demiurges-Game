using Godot;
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

    public Player ToPlayer()
    {
        if (Players.TryGetByPlayerId(this.PlayerId, out Player player)) return player; 
        Player newPlayer = new Player(this.PlayerId, this.Color);
        Players.AddPlayer(newPlayer);
        return newPlayer;
    }
}
