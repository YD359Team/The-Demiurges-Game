using System;

namespace TheDemiurgesGame.Scripts.Enums;

[Flags]
public enum DamageFlags : byte
{
    IsDirected = 1,
    IsReflected = 1 << 1,
    CanBeLethal = 1 << 2,
}