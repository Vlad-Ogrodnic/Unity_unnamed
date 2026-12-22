using System;
using Game.Core;
using Game.Items;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// Fires projectiles towards the aim while <see cref="TriggerHeld"/> is true.
    /// Doesn't know who pulls the trigger: the player's input or an enemy's AI.
    /// </summary>
    public sealed class RangedAttack : MonoBehaviour
    {
        // Projectiles created up front, so the first shots of a fight don't instantiate.
        private const int PoolPrewarm = 8;

        [SerializeField] private RangedAttackConfig _config;

        [Tooltip("Component implementing IAimProvider (e.g. PlayerAim).")]
        [SerializeField] private MonoBehaviour _aimSource;

        [Tooltip("Optional component implementing IStatProvider (PlayerStats). Empty = plain config values (enemies).")]
        [SerializeField] private MonoBehaviour _statsSource;

        private IAimProvider _aim;
        private IStatProvider _stats;
        private PrefabPool<Projectile> _pool;
        private Action<Projectile> _release;
        private Transform _projectileContainer;
        private float _nextShotTime;

        /// <summary>A projectile left. Several can leave in the same frame (a fan, a ring).</summary>
        public event Action Fired;

        public bool TriggerHeld { get; set; }

        private void Awake()
        {
            _aim = _aimSource as IAimProvider;
            if (_aim == null)
                throw new InvalidOperationException($"{name}: RangedAttack needs an aim source that implements IAimProvider.");

            _stats = _statsSource as IStatProvider;

            // Projectiles live outside the shooter so they don't move with it.
            _projectileContainer = new GameObject($"{name} Projectiles").transform;
            _pool = new PrefabPool<Projectile>(_config.ProjectilePrefab, _projectileContainer);
            _pool.Prewarm(PoolPrewarm);
            _release = _pool.Release;
        }

        private void OnDestroy()
        {
            _pool?.Dispose();
            if (_projectileContainer != null)
                Destroy(_projectileContainer.gameObject);
        }

        private void Update()
        {
            if (!TriggerHeld || Time.time < _nextShotTime)
                return;

            Fire();
            _nextShotTime = Time.time + 1f / _stats.EvaluateOr(StatType.FireRate, _config.FireRate);
        }

        /// <summary>One shot: usually a single projectile, or a fan centred on the aim with extra projectiles.</summary>
        private void Fire()
        {
            int count = 1 + Mathf.Max(0, _stats.EvaluateIntOr(StatType.ExtraProjectiles, 0));
            float angle = -(count - 1) * 0.5f * _config.SpreadDegrees;
            for (int i = 0; i < count; i++, angle += _config.SpreadDegrees)
                FireOnce(Quaternion.AngleAxis(angle, Vector3.up) * _aim.AimDirection);
        }

        /// <summary>Fires one projectile in a given direction right now, ignoring the fire rate (e.g. a boss's ring of shots).</summary>
        public void FireOnce(Vector3 direction)
        {
            direction = PlanarMath.FlattenAndNormalize(direction);
            if (direction == Vector3.zero)
                return;
            Vector3 origin = transform.position + Vector3.up * _config.SpawnHeight + direction * _config.SpawnOffset;
            Projectile projectile = _pool.Get(origin, Quaternion.LookRotation(direction, Vector3.up));
            projectile.Launch(direction, _config.BuildStats(_stats), gameObject, _release);
            Fired?.Invoke();
        }
    }
}
