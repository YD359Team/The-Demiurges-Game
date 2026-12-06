using System;
using System.Collections.Generic;
using System.Text;
using TheDemiurgesGame.Scripts.Entities;
using TheDemiurgesGame.Scripts.Enums;

namespace TheDemiurgesGame.Scripts.StaticData;

public static class Heroes
{
    public static Hero TestHero = new Hero()
    {
        Name = "Hero",
        PersonalName = "John Doe",
        MaxLife = 100,
        Life = 100,
        MaxMana = 100,
        Mana = 100,
        PrimaryAttribute = PrimaryAttributes.Agility,
        Strength = 20,
        Agility = 25,
        Intelligence = 22,
    };
}
