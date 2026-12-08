using TheDemiurgesGame.Scripts.Enums;

namespace TheDemiurgesGame.Scripts.Entities;

public class Player : GameHandle
{
    public int PlayerId { get; }
    public PlayerColors Color { get; }

    public Player(int playerId, PlayerColors color)
    {
        Color = color;
        PlayerId = playerId;
    }
}
