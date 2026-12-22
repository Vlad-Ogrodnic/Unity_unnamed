using Game.Combat;
using Game.Core;
using Game.Items;
using Game.Player;
using UnityEngine;

namespace Game.Feedback
{
    /// <summary>The sounds of what the player does and what happens to them. The hits they land are heard from the enemy (<see cref="EnemySounds"/>).</summary>
    public sealed class PlayerSounds : MonoBehaviour
    {
        [SerializeField] private SoundBank _bank;
        [SerializeField] private Health _health;
        [SerializeField] private RangedAttack _ranged;
        [SerializeField] private MeleeAttack _melee;
        [SerializeField] private BombThrower _bombs;
        [SerializeField] private PlayerPotionUse _potions;
        [SerializeField] private PlayerItems _items;
        [SerializeField] private PlayerUpgrades _upgrades;

        private void OnEnable()
        {
            _health.Damaged += OnDamaged;
            _ranged.Fired += OnFired;
            _melee.Swung += OnSwung;
            _bombs.BombThrown += OnBombThrown;
            _bombs.BombExploded += OnBombExploded;
            _bombs.ThrowDenied += OnDenied;
            _potions.Drunk += OnPotionDrunk;
            _potions.UseFailed += OnDenied;
            _items.Taken += OnItemTaken;
            _upgrades.Purchased += OnPurchased;
            _upgrades.PurchaseDenied += OnPurchaseDenied;
        }

        private void OnDisable()
        {
            _health.Damaged -= OnDamaged;
            _ranged.Fired -= OnFired;
            _melee.Swung -= OnSwung;
            _bombs.BombThrown -= OnBombThrown;
            _bombs.BombExploded -= OnBombExploded;
            _bombs.ThrowDenied -= OnDenied;
            _potions.Drunk -= OnPotionDrunk;
            _potions.UseFailed -= OnDenied;
            _items.Taken -= OnItemTaken;
            _upgrades.Purchased -= OnPurchased;
            _upgrades.PurchaseDenied -= OnPurchaseDenied;
        }

        private void OnDamaged(DamageInfo _) => _bank.Play(SoundId.PlayerHurt);
        private void OnFired() => _bank.Play(SoundId.PlayerShot);
        private void OnSwung(Vector3 _) => _bank.Play(SoundId.MeleeSwing);
        private void OnBombThrown() => _bank.Play(SoundId.BombThrow);
        private void OnBombExploded() => _bank.Play(SoundId.Explosion);
        private void OnPotionDrunk() => _bank.Play(SoundId.PotionDrink);
        private void OnItemTaken(ItemDefinition _) => _bank.Play(SoundId.ItemTaken);
        private void OnPurchased() => _bank.Play(SoundId.ForgePurchase);
        private void OnPurchaseDenied(PlayerUpgrades.DenyReason _) => _bank.Play(SoundId.Denied);
        private void OnDenied() => _bank.Play(SoundId.Denied);
    }
}
