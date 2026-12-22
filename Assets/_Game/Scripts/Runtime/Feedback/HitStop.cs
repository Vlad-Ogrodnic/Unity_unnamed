using Game.Core;
using UnityEngine;

namespace Game.Feedback
{
    /// <summary>Freezes game time for a few frames (GDD ch. 4: melee hits, later bomb explosions). One per scene.</summary>
    public sealed class HitStop : MonoBehaviour
    {
        private float _endTime;
        private bool _active;

        public void Play(float duration)
        {
            if (duration <= 0f)
                return;

            _endTime = Mathf.Max(_active ? _endTime : 0f, Time.unscaledTime + duration);
            _active = true;
            GameTime.Freeze(this, blocksInput: false);
        }

        private void Update()
        {
            if (_active && Time.unscaledTime >= _endTime)
                Stop();
        }

        private void OnDisable()
        {
            if (_active)
                Stop();
        }

        private void Stop()
        {
            _active = false;
            GameTime.Release(this);
        }
    }
}
