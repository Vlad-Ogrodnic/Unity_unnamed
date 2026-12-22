using System.Collections.Generic;
using Game.Core;
using Game.Dungeon;
using Game.Enemies;
using Game.Rooms;
using UnityEngine;

namespace Game.Feedback
{
    /// <summary>
    /// Small numbers that pop up over enemies when the player hurts them. One per scene; the texts are made once
    /// and reused, the oldest first. Runs in game time, so numbers hold still during hit stop and pause.
    /// </summary>
    public sealed class DamageNumbers : MonoBehaviour
    {
        // Sharp text: large glyphs, scaled down to the size in the config.
        private const int GlyphSize = 64;
        private const float UnitsPerGlyph = 10f / GlyphSize;

        [SerializeField] private FeedbackConfig _config;
        [SerializeField] private FloorBuilder _floor;
        [SerializeField] private Font _font;

        [Tooltip("The numbers face it.")]
        [SerializeField] private Transform _camera;

        private readonly List<Watch> _watched = new List<Watch>();
        private readonly Dictionary<int, string> _labels = new Dictionary<int, string>();
        private Number[] _numbers;
        private int _next;

        private void Awake()
        {
            _numbers = new Number[_config.DamageNumberCount];
            for (int i = 0; i < _numbers.Length; i++)
                _numbers[i] = CreateNumber();
        }

        private void OnEnable() => _floor.FloorBuilt += OnFloorBuilt;

        private void OnDisable()
        {
            _floor.FloorBuilt -= OnFloorBuilt;
            ForgetEnemies();
        }

        private void OnFloorBuilt(FloorLayout _, IReadOnlyList<Room> rooms)
        {
            ForgetEnemies();
            foreach (Room room in rooms)
            {
                foreach (Health enemy in room.Enemies)
                    Track(enemy);
            }
        }

        private void Track(Health enemy) => _watched.Add(new Watch(this, enemy));

        private void ForgetEnemies()
        {
            foreach (Watch watch in _watched)
                watch.Stop();
            _watched.Clear();
        }

        private void Show(int amount, Vector3 position)
        {
            Number number = _numbers[_next];
            _next = (_next + 1) % _numbers.Length;

            if (!_labels.TryGetValue(amount, out string label))
            {
                label = amount.ToString();
                _labels.Add(amount, label);
            }

            // To the side at random, so quick hits don't cover each other.
            float side = Random.Range(-1f, 1f) * _config.DamageNumberSpread;
            number.Start = position + Vector3.up * _config.DamageNumberHeight + _camera.right * side;
            number.Age = 0f;
            number.IsShown = true;
            number.Text.text = label;
            number.Transform.rotation = _camera.rotation;
            Place(number);
            number.Object.SetActive(true);
        }

        private void Update()
        {
            foreach (Number number in _numbers)
            {
                if (!number.IsShown)
                    continue;

                number.Age += Time.deltaTime;
                if (number.Age < _config.DamageNumberDuration)
                {
                    Place(number);
                    continue;
                }
                number.IsShown = false;
                number.Object.SetActive(false);
            }
        }

        // Rises quickly, then slows down and shrinks away.
        private void Place(Number number)
        {
            float t = number.Age / _config.DamageNumberDuration;
            float risen = 1f - (1f - t) * (1f - t);
            number.Transform.position = number.Start + _camera.up * (risen * _config.DamageNumberRise);
            number.Transform.localScale = Vector3.one * (_config.DamageNumberSize * (1f - t * t * t));
        }

        private Number CreateNumber()
        {
            var holder = new GameObject("DamageNumber");
            holder.transform.SetParent(transform, false);
            holder.SetActive(false);

            var text = holder.AddComponent<TextMesh>();
            text.font = _font;
            text.fontSize = GlyphSize;
            text.characterSize = UnitsPerGlyph;
            text.fontStyle = FontStyle.Bold;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.color = _config.DamageNumberColor;

            var face = holder.GetComponent<MeshRenderer>();
            face.sharedMaterial = _font.material;
            face.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            face.receiveShadows = false;
            return new Number { Object = holder, Transform = holder.transform, Text = text };
        }

        private sealed class Number
        {
            public GameObject Object;
            public Transform Transform;
            public TextMesh Text;
            public Vector3 Start;
            public float Age;
            public bool IsShown;
        }

        /// <summary>Knows whose hit it was, which <see cref="Health.Damaged"/> doesn't say.</summary>
        private sealed class Watch
        {
            private readonly DamageNumbers _owner;
            private readonly Health _enemy;
            private readonly IEnemySpawner _spawner;
            private readonly ISummoner _summoner;

            public Watch(DamageNumbers owner, Health enemy)
            {
                _owner = owner;
                _enemy = enemy;
                _enemy.Damaged += OnDamaged;
                if (enemy.TryGetComponent(out _spawner))
                    _spawner.Spawned += owner.Track;
                if (enemy.TryGetComponent(out _summoner))
                    _summoner.Summoned += owner.Track;
            }

            public void Stop()
            {
                _enemy.Damaged -= OnDamaged;
                if (_spawner != null)
                    _spawner.Spawned -= _owner.Track;
                if (_summoner != null)
                    _summoner.Summoned -= _owner.Track;
            }

            private void OnDamaged(DamageInfo damage)
            {
                // Other = not an attack, e.g. the minions that die with their boss.
                if (damage.Kind != DamageKind.Other && FeedbackSettings.ShowDamageNumbers)
                    _owner.Show(damage.Amount, _enemy.transform.position);
            }
        }
    }
}
