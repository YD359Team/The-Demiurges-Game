using System;
using System.Collections.Generic;
using System.Text;
using TheDemiurgesGame.Scripts.Entities;
using TheDemiurgesGame.Scripts.Enums;

namespace TheDemiurgesGame.Scripts.Data;

public readonly record struct DamageData(
    Unit From,
    Unit To,
    float SourceDamage,
    DamageSources DamageSource,
    DamageTypes DamageType,
    DamageFlags DamageFlags,
    DamagePipelineSteps PipelineStep
);
