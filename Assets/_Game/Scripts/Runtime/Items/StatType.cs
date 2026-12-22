namespace Game.Items
{
    /// <summary>
    /// Player values that items and Forge upgrades can change (GDD ch. 3, Stats).
    /// Stored by number in assets: only add at the end.
    /// </summary>
    public enum StatType
    {
        MaxHealth,
        MoveSpeed,
        RangedDamage,
        FireRate,
        ProjectileSpeed,
        ProjectileRange,
        MeleeDamage,
        MeleeRange,
        MeleeArc,
        MeleeCooldown,
        MaxPotions,

        /// <summary>Projectiles fired on top of the first one, spread in a fan.</summary>
        ExtraProjectiles,

        /// <summary>Enemies a projectile passes through before it stops.</summary>
        Pierce,

        /// <summary>Times a projectile bounces off walls and obstacles.</summary>
        Ricochet
    }
}
