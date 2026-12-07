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
        Name = "Hero",
        PersonalName = "John Doe",
        MaxLife = 100,
        MaxMana = 100,
        PrimaryAttribute = PrimaryAttributes.Agility,
        Strength = 20,
        Agility = 25,
        Intelligence = 22,
    };
}
