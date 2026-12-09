using Godot;
using System;
using System.Collections.Generic;
using System.Text;
using TheDemiurgesGame.Scripts.Entities;
using TheDemiurgesGame.Scripts.GameObjects;

namespace TheDemiurgesGame.Scripts.Helpers;

internal static class WorldHelper
{
    public static T? FindGameObjectAtPosition<T>(Vector2 worldPoint, PhysicsDirectSpaceState2D spaceState) where T : class
    {
        var query = new PhysicsPointQueryParameters2D
        {
            Position = worldPoint,
            CollideWithBodies = true,
            CollideWithAreas = false
        };

        var results = spaceState.IntersectPoint(query, 32);

        foreach (var result in results)
        {
            var collider = result["collider"].AsGodotObject();

            if (collider is T gameObject)
            {
                return gameObject;
            }
        }

        return null;
    }
}
