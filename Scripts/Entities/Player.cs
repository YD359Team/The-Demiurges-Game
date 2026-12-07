using TheDemiurgesGame.Scripts.Enums;

namespace TheDemiurgesGame.Scripts.Entities;

public class Player : GameHandle
{
    public PlayerColors Color { get; }
    public int PlayerId { get; }

    public Player(PlayerColors color, int playerId)
    {
        Color = color;
        PlayerId = playerId;
    }
}
