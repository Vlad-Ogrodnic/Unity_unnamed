using Game.Combat;
using UnityEngine;

namespace Game.Feedback
{
    /// <summary>On a projectile: a flash where it is fired and a puff where it hits. Nothing when it only runs out of range.</summary>
    [RequireComponent(typeof(Projectile))]
    public sealed class ProjectileEffects : MonoBehaviour
    {
        [SerializeField] private EffectBank _bank;
        [SerializeField] private Color _color = Color.white;

        private Projectile _projectile;

        private void Awake() => _projectile = GetComponent<Projectile>();

        private void OnEnable()
        {
            _projectile.Launched += OnLaunched;
            _projectile.Impacted += OnImpacted;
        }

        private void OnDisable()
        {
            _projectile.Launched -= OnLaunched;
            _projectile.Impacted -= OnImpacted;
        }

        private void OnLaunched(Vector3 position, Vector3 direction) => _bank.Play(EffectId.MuzzleFlash, position, direction, _color);

        private void OnImpacted(Vector3 position, Vector3 normal) => _bank.Play(EffectId.ProjectileImpact, position, normal, _color);
    }
}
