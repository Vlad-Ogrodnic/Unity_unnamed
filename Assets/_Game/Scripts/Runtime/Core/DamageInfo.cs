using UnityEngine;

namespace Game.Core
{
    /// <summary>What kind of attack a hit comes from, for targets that react differently to each.</summary>
    public enum DamageKind
    {
        Other,
        Ranged,
        Melee,
        Explosion
    }

    /// <summary>One hit: how much damage, where it came from and how hard it pushes.</summary>
    public readonly struct DamageInfo
    {
        public readonly int Amount;

        /// <summary>Knockback direction, normalized on the XZ plane (zero if none).</summary>
        public readonly Vector3 Direction;

        public readonly float KnockbackForce;

        /// <summary>The object that caused the hit (attacker, projectile, bomb). May be null.</summary>
        public readonly GameObject Source;

        public readonly DamageKind Kind;

        public DamageInfo(int amount, Vector3 direction, float knockbackForce, GameObject source, DamageKind kind = DamageKind.Other)
        {
            Amount = amount;
            Direction = PlanarMath.FlattenAndNormalize(direction);
            KnockbackForce = knockbackForce;
            Source = source;
            Kind = kind;
        }
    }
}
