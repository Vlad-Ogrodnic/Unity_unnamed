using System;
using Game.Core;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// A straight-flying projectile. Each frame it sphere-casts along its path, so it can't
    /// skip through thin colliders at high speed. What it can hit comes from the collision
    /// matrix for its own layer (PlayerProjectile / EnemyProjectile), not from code.
    /// </summary>
    public sealed class Projectile : MonoBehaviour
    {
        // Keeps a bounced projectile from starting inside the wall it just hit.
        private const float BounceSkin = 0.01f;

        private static readonly Collider[] OverlapBuffer = new Collider[4];
        private static readonly RaycastHit[] HitBuffer = new RaycastHit[8];

        private ProjectileStats _stats;
        private Vector3 _direction;
        private float _remainingRange;
        private GameObject _source;
        private Action<Projectile> _release;
        private int _hitMask;
        private bool _flying;
        private bool _checkSpawnOverlap;
        private int _pierceLeft;
        private int _ricochetsLeft;

        // The collider just pierced or bounced off, so the next cast doesn't hit it again.
        private Collider _passed;

        /// <summary>It was fired. Carries where from and the flight direction.</summary>
        public event Action<Vector3, Vector3> Launched;

        /// <summary>It ended on something (not by running out of range). Carries where and the surface's normal.</summary>
        public event Action<Vector3, Vector3> Impacted;

        private void Awake()
        {
            _hitMask = PhysicsLayers.CollisionMaskFor(gameObject.layer);
        }

        /// <param name="direction">Flight direction; flattened to XZ.</param>
        /// <param name="stats">Damage, speed, range, radius, knockback.</param>
        /// <param name="source">Who fired it; passed on in <see cref="DamageInfo.Source"/>.</param>
        /// <param name="release">Returns the projectile to its pool when it hits or runs out of range.</param>
        public void Launch(Vector3 direction, in ProjectileStats stats, GameObject source, Action<Projectile> release)
        {
            _direction = PlanarMath.FlattenAndNormalize(direction);
            _stats = stats;
            _remainingRange = stats.Range;
            _source = source;
            _release = release;
            _flying = _direction != Vector3.zero;
            _checkSpawnOverlap = true;
            _pierceLeft = stats.Pierce;
            _ricochetsLeft = stats.Ricochets;
            _passed = null;
            if (_flying)
                Launched?.Invoke(transform.position, _direction);
            else
                Despawn();
        }

        private void Update()
        {
            if (!_flying)
                return;

            Vector3 position = transform.position;

            // A sphere cast misses colliders it starts inside of (e.g. firing point-blank into a wall).
            if (_checkSpawnOverlap)
            {
                _checkSpawnOverlap = false;
                int count = Physics.OverlapSphereNonAlloc(position, _stats.Radius, OverlapBuffer, _hitMask, QueryTriggerInteraction.Ignore);
                if (count > 0 && !TryPierce(PreferTarget(count)))
                {
                    Impacted?.Invoke(position, -_direction);
                    Despawn();
                    return;
                }
            }

            float step = Mathf.Min(_stats.Speed * Time.deltaTime, _remainingRange);
            if (TryFindHit(position, step, out RaycastHit hit))
            {
                transform.position = position + _direction * hit.distance;
                _remainingRange -= hit.distance;
                // After a pierce or a bounce it flies on from here next frame.
                if (!TryPierce(hit.collider) && !TryRicochet(hit))
                {
                    // Distance 0 means it already overlapped; then the hit has no contact point.
                    Impacted?.Invoke(hit.distance > 0f ? hit.point : position, hit.normal);
                    Despawn();
                }
                return;
            }

            transform.position = position + _direction * step;
            _remainingRange -= step;
            if (_remainingRange <= 0f)
                Despawn();
        }

        /// <summary>Of the overlapped colliders, one that can be damaged, so a wall right behind an enemy doesn't swallow the shot.</summary>
        private static Collider PreferTarget(int count)
        {
            for (int i = 0; i < count; i++)
            {
                if (OverlapBuffer[i].GetComponentInParent<IDamageable>() != null)
                    return OverlapBuffer[i];
            }
            return OverlapBuffer[0];
        }

        /// <summary>The nearest thing in the way, except what was just pierced or bounced off.</summary>
        private bool TryFindHit(Vector3 position, float distance, out RaycastHit nearest)
        {
            nearest = default;
            bool found = false;
            int count = Physics.SphereCastNonAlloc(position, _stats.Radius, _direction, HitBuffer, distance, _hitMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (HitBuffer[i].collider == _passed || (found && HitBuffer[i].distance >= nearest.distance))
                    continue;
                nearest = HitBuffer[i];
                found = true;
            }
            return found;
        }

        /// <summary>Damages the target, if it is one. Returns true if the projectile goes on through it.</summary>
        private bool TryPierce(Collider other)
        {
            IDamageable target = other.GetComponentInParent<IDamageable>();
            if (target == null)
                return false;

            bool damaged = target.TryTakeDamage(new DamageInfo(_stats.Damage, _direction, _stats.KnockbackForce, _source, DamageKind.Ranged));
            if (!damaged || _pierceLeft <= 0)
                return false;

            _pierceLeft--;
            _passed = other;
            return true;
        }

        /// <summary>Bounces off walls and obstacles, never off something that can be damaged.</summary>
        private bool TryRicochet(in RaycastHit hit)
        {
            if (_ricochetsLeft <= 0 || hit.collider.GetComponentInParent<IDamageable>() != null)
                return false;

            Vector3 normal = PlanarMath.FlattenAndNormalize(hit.normal);
            // Distance 0 means it already overlapped; then there's no usable surface to bounce off.
            if (normal == Vector3.zero || hit.distance <= 0f)
                return false;

            _ricochetsLeft--;
            _direction = PlanarMath.FlattenAndNormalize(Vector3.Reflect(_direction, normal));
            _passed = hit.collider;
            transform.SetPositionAndRotation(transform.position + normal * BounceSkin, Quaternion.LookRotation(_direction, Vector3.up));
            return true;
        }

        private void Despawn()
        {
            _flying = false;
            Action<Projectile> release = _release;
            _release = null;
            if (release != null)
                release(this);
            else
                gameObject.SetActive(false);
        }
    }
}
