using TheDemiurgesGame.Scripts.Definitions;
using TheDemiurgesGame.Scripts.Enums;

namespace TheDemiurgesGame.Scripts.StaticData;

public static class PlayerDefinitions
{
    public static PlayerDefinition Player1 => new PlayerDefinition() { PlayerId = 0, Color = PlayerColors.Red };
    public static PlayerDefinition Player2 => new PlayerDefinition() { PlayerId = 1, Color = PlayerColors.Blue };
    public static PlayerDefinition Player3 => new PlayerDefinition() { PlayerId = 2, Color = PlayerColors.Violet };
    public static PlayerDefinition Player4 => new PlayerDefinition() { PlayerId = 3, Color = PlayerColors.Green };
    public static PlayerDefinition NeutralPassive => new PlayerDefinition() { PlayerId = 4, Color = PlayerColors.Gray };
    public static PlayerDefinition Enemy => new PlayerDefinition() { PlayerId = 5, Color = PlayerColors.Yellow };
}
