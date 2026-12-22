namespace Game.Feedback
{
    /// <summary>Every particle effect of a run. The numbers are saved in the EffectBank: don't renumber, only add.</summary>
    public enum EffectId
    {
        EnemyDeath = 0,
        BossDeath = 1,
        ProjectileImpact = 2,
        MuzzleFlash = 3,
        ObstacleBreak = 4,
        PickupTaken = 5
    }
}
