using UnityEngine;

namespace SoldierGame.Combat
{
    /// <summary>
    /// Anything a bullet can hurt: barrels, enemies, the boss. Keeps the bullet
    /// blind to concrete types so new hittable objects need no bullet changes.
    /// </summary>
    public interface IDamageable
    {
        /// <summary>True while the object still has health and can take hits.</summary>
        bool IsAlive { get; }

        /// <summary>World position used to spawn hit feedback.</summary>
        Vector3 Position { get; }

        /// <summary>Apply damage. Returns the amount actually absorbed.</summary>
        float TakeDamage(float amount);
    }
}
