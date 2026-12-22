using System;
using System.Collections.Generic;
using Game.Core;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// A thrown bomb: flies in an arc over everything and explodes where it lands. The explosion hits
    /// all in its radius once, through obstacles and whatever the team, and breaks destructible obstacles.
    /// </summary>
    public sealed class Bomb : MonoBehaviour
    {
        // The blast is measured at mid-height of the characters, where their colliders are widest.
        private const float BlastHeight = 0.5f;

        private BombConfig _config;
        private GameObject _source;
        private Vector3 _from;
        private Vector3 _to;
        private float _time;
        private bool _flying;

        /// <summary>For visuals and impact feedback.</summary>
        public event Action Exploded;

        /// <summary>The point of the floor under the bomb.</summary>
        public Vector3 GroundPosition { get; private set; }

        public float ExplosionRadius => _config.ExplosionRadius;

        /// <param name="from">Point on the floor it is thrown from.</param>
        /// <param name="to">Point on the floor where it lands.</param>
        /// <param name="source">Who threw it; passed on in <see cref="DamageInfo.Source"/>.</param>
        public void Launch(Vector3 from, Vector3 to, BombConfig config, GameObject source)
        {
            _from = from;
            _to = to;
            _config = config;
            _source = source;
            _time = 0f;
            _flying = true;
            Place(0f);
        }

        private void Update()
        {
            if (!_flying)
                return;

            _time += Time.deltaTime;
            float t = Mathf.Clamp01(_time / _config.FlightTime);
            Place(t);
            if (t >= 1f)
                Explode();
        }

        private void Place(float t)
        {
            GroundPosition = Vector3.Lerp(_from, _to, t);
            float height = Mathf.Lerp(_config.ThrowHeight, 0f, t) + _config.ArcHeight * 4f * t * (1f - t);
            transform.position = GroundPosition + Vector3.up * height;
        }

        private void Explode()
        {
            _flying = false;
            var hit = new HashSet<IDamageable>();
            Vector3 throwDirection = PlanarMath.Direction(_from, _to, Vector3.forward);

            // Rare enough that the allocated array doesn't matter, and it never misses targets like a full buffer would.
            foreach (Collider other in Physics.OverlapSphere(_to + Vector3.up * BlastHeight, _config.ExplosionRadius, Physics.AllLayers, QueryTriggerInteraction.Ignore))
            {
                DestructibleObstacle obstacle = other.GetComponentInParent<DestructibleObstacle>();
                if (obstacle != null)
                {
                    obstacle.Break();
                    continue;
                }

                IDamageable target = other.GetComponentInParent<IDamageable>();
                if (target == null || !hit.Add(target))
                    continue;

                int damage = target.Team == Team.Player ? _config.PlayerDamage : _config.EnemyDamage;
                Vector3 push = PlanarMath.Direction(_to, other.transform.position, throwDirection);
                target.TryTakeDamage(new DamageInfo(damage, push, _config.KnockbackForce, _source, DamageKind.Explosion));
            }

            Exploded?.Invoke();
            Destroy(gameObject, _config.LingerDuration);
        }
    }
}
