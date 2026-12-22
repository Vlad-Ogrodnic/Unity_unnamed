using System.Collections.Generic;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Spots of the floor that glow for a while, then burst and burn: standing on a burning one hurts.
    /// On the root of the enemy that makes them, so they go out when it dies.
    /// </summary>
    public sealed class EruptionField : MonoBehaviour
    {
        public readonly struct Eruption
        {
            public readonly Vector3 Position;
            public readonly float StartTime;
            public readonly float BurstTime;
            public readonly float EndTime;

            public Eruption(Vector3 position, float startTime, float burstTime, float endTime)
            {
                Position = position;
                StartTime = startTime;
                BurstTime = burstTime;
                EndTime = endTime;
            }
        }

        [SerializeField, Min(0.1f)] private float _radius = 0.85f;
        [SerializeField, Min(0)] private int _damage = 1;
        [SerializeField, Min(0f)] private float _knockbackForce = 4f;

        private readonly List<Eruption> _eruptions = new List<Eruption>();

        public float Radius => _radius;
        public IReadOnlyList<Eruption> Eruptions => _eruptions;

        /// <param name="delay">Seconds before it starts to glow.</param>
        /// <param name="warning">Seconds it glows before it bursts.</param>
        /// <param name="burn">Seconds it burns.</param>
        public void Add(Vector3 position, float delay, float warning, float burn)
        {
            float start = Time.time + delay;
            _eruptions.Add(new Eruption(position, start, start + warning, start + warning + burn));
        }

        private void OnDisable() => _eruptions.Clear();

        private void FixedUpdate()
        {
            for (int i = _eruptions.Count - 1; i >= 0; i--)
            {
                Eruption eruption = _eruptions[i];
                if (Time.time >= eruption.EndTime)
                    _eruptions.RemoveAt(i);
                else if (Time.time >= eruption.BurstTime)
                    PlayerHit.InCircle(eruption.Position, _radius, _damage, _knockbackForce, gameObject);
            }
        }
    }
}
