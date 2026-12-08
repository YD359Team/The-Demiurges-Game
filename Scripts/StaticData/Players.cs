using System;
using System.Collections.Generic;
using System.Text;
using TheDemiurgesGame.Scripts.Entities;
using TheDemiurgesGame.Scripts.Enums;

namespace TheDemiurgesGame.Scripts.StaticData;

public static class Players
{
    private static readonly Dictionary<int, Player> _dictionary = new(6);

    public static void AddPlayer(Player player)
    {
        _dictionary.Add(player.PlayerId, player);
    }

    public static bool TryGetByPlayerId(int playerId, out Player? player)
    {
        if (_dictionary.TryGetValue(playerId, out player)) return true;
        return false;
    }
}
