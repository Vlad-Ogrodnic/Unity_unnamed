using Game.Core;
using Game.Enemies;
using UnityEngine;

namespace Game.Feedback
{
    /// <summary>
    /// On the root of any enemy: it breaks into small pieces when it dies, more of them for a boss.
    /// The Slime King also splashes when it lands.
    /// They belong to the scene's EffectPlayer, so they stay when the enemy disappears.
    /// </summary>
    [RequireComponent(typeof(Health))]
    public sealed class EnemyEffects : MonoBehaviour
    {
        [SerializeField] private EffectBank _bank;
        [SerializeField] private Color _color = Color.red;

        private Health _health;
        private SlimeKingBehaviour _king;
        private EffectId _death;

        private void Awake()
        {
            _health = GetComponent<Health>();
            _king = GetComponent<SlimeKingBehaviour>();
            _death = TryGetComponent(out IBoss _) ? EffectId.BossDeath : EffectId.EnemyDeath;
        }

        private void OnEnable()
        {
            _health.Died += OnDied;
            if (_king != null)
                _king.Impacted += OnLanded;
        }

        private void OnDisable()
        {
            _health.Died -= OnDied;
            if (_king != null)
                _king.Impacted -= OnLanded;
        }

        // Splashes a little of itself around.
        private void OnLanded() => _bank.Play(EffectId.EnemyDeath, transform.position, Vector3.up, _color);

        private void OnDied() => _bank.Play(_death, transform.position, Vector3.up, _color);
    }
}
