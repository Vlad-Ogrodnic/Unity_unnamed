namespace Game.Combat
{
    /// <summary>What a projectile does once fired. Built by the attack from its config and the shooter's stats.</summary>
    public readonly struct ProjectileStats
    {
        public readonly int Damage;
        public readonly float Speed;
        public readonly float Range;
        public readonly float Radius;
        public readonly float KnockbackForce;

        /// <summary>How many targets it passes through before it stops.</summary>
        public readonly int Pierce;

        /// <summary>How many times it bounces off walls and obstacles.</summary>
        public readonly int Ricochets;

        public ProjectileStats(int damage, float speed, float range, float radius, float knockbackForce, int pierce = 0, int ricochets = 0)
        {
            Damage = damage;
            Speed = speed;
            Range = range;
            Radius = radius;
            KnockbackForce = knockbackForce;
            Pierce = pierce;
            Ricochets = ricochets;
        }
    }
}
