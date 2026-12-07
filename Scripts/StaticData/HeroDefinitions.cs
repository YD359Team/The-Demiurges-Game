using System;
using System.Collections.Generic;
using System.Text;
using TheDemiurgesGame.Scripts.Definitions;
using TheDemiurgesGame.Scripts.Entities;
using TheDemiurgesGame.Scripts.Enums;

namespace TheDemiurgesGame.Scripts.StaticData;

public static class HeroDefinitions
{
    public static HeroDefinition TestHero() => new HeroDefinition()
    {
        OwningPlayer = PlayerDefinitions.Player1,
        Name = "Hero",
        BaseAttackDamage = 20,
        AttackDiceSides = 6,
        AttackDiceCount = 2,
        BaseAttackInterval = 1.7f,
        AttackMode = AttackModes.Melee,
        AttackRange = 150,
        BaseArmor = 1,
        MaxLife = 100,
        MaxMana = 100,
        PersonalName = "John Doe",
        PrimaryAttribute = PrimaryAttributes.Agility,
        Strength = 20,
        Agility = 25,
        Intelligence = 22,
        Level = 1,
    };
}
