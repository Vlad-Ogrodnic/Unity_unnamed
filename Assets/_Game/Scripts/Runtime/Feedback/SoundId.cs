namespace Game.Feedback
{
    /// <summary>Every sound effect of a run. The numbers are saved in the SoundBank and in prefabs: don't renumber, only add.</summary>
    public enum SoundId
    {
        PlayerShot = 0,
        EnemyShot = 1,
        MeleeSwing = 2,
        MeleeHit = 3,
        ProjectileHit = 4,
        BlockedHit = 5,
        PlayerHurt = 6,
        EnemyDeath = 7,
        BossDeath = 8,
        PotionDrink = 9,
        Denied = 10,
        PickupItem = 11,
        PickupCoins = 12,
        ItemTaken = 13,
        ForgePurchase = 14,
        BombThrow = 15,
        Explosion = 16,
        ChargeWarning = 17,
        LaserWarning = 18,
        LaserFire = 19,
        DoorsClose = 20,
        DoorsOpen = 21,
        FloorComplete = 22,
        Victory = 23,
        Death = 24
    }
}
