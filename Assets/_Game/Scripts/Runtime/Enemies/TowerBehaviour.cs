using System.Collections.Generic;
using Game.Combat;
using Game.Core;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// The Tower boss (GDD ch. 6). Never moves. Alternates attack patterns with short pauses, never the
    /// same one twice in a row: spiral, aimed burst, warned lasers, summoned Shooters (they die with it).
    /// At half health it attacks slightly faster. When it can be hurt is up to <see cref="TowerArmor"/>;
    /// the attacks don't care whether it is open.
    /// </summary>
    public sealed class TowerBehaviour : MonoBehaviour, IEnemyBehaviour, IAimProvider, IBoss, ISummoner
    {
        private enum Pattern
        {
            None,
            Spiral,
            Burst,
            Laser,
            Summon
        }

        private const float MinionSpawnDistance = 2f;

        [SerializeField] private TowerConfig _config;
        [SerializeField] private Health _health;
        [SerializeField] private RangedAttack _spiral;
        [SerializeField] private RangedAttack _burst;
        [SerializeField] private LaserAttack _laser;
        [SerializeField] private Transform _target;

        private readonly List<Pattern> _choices = new List<Pattern>();
        private readonly List<Health> _minions = new List<Health>();

        public event System.Action<Health> Summoned;

        private Pattern _current;
        private Pattern _last;
        private int _stepsLeft;
        private float _nextStepTime;
        private float _spiralAngle;
        private float _spiralTurn;
        private bool _secondPhase;

        public string DisplayName => _config.DisplayName;
        public Vector3 AimDirection => _target != null ? PlanarMath.Direction(transform.position, _target.position, Vector3.forward) : Vector3.forward;
        public Vector3 AimPoint => _target != null ? _target.position : transform.position;

        public void SetTarget(Transform target) => _target = target;

        private void OnEnable()
        {
            _health.Damaged += OnDamaged;
            _health.Died += OnDied;
            _current = Pattern.None;
            _nextStepTime = Time.time + _config.StartDelay;
        }

        private void OnDisable()
        {
            _health.Damaged -= OnDamaged;
            _health.Died -= OnDied;
        }

        private void FixedUpdate()
        {
            if (_target == null || Time.time < _nextStepTime)
                return;

            switch (_current)
            {
                case Pattern.None:
                    StartPattern(ChoosePattern());
                    break;
                case Pattern.Spiral:
                    FireSpiralStep();
                    NextStep(_config.SpiralInterval);
                    break;
                case Pattern.Burst:
                    _burst.FireOnce(AimDirection);
                    NextStep(_config.BurstInterval);
                    break;
                case Pattern.Laser:
                    if (_laser.Phase != LaserAttack.LaserPhase.Idle)
                        break;
                    if (_stepsLeft == 0)
                    {
                        EndPattern();
                        break;
                    }
                    _stepsLeft--;
                    _laser.Begin(AimDirection, _config.LaserLines, SpeedUp);
                    break;
                case Pattern.Summon:
                    SpawnMinions();
                    EndPattern();
                    break;
            }
        }

        private Pattern ChoosePattern()
        {
            _choices.Clear();
            _choices.Add(Pattern.Spiral);
            _choices.Add(Pattern.Burst);
            _choices.Add(Pattern.Laser);
            if (_config.MinionPrefab != null && !AnyMinionAlive())
                _choices.Add(Pattern.Summon);
            _choices.Remove(_last);
            return _choices[Random.Range(0, _choices.Count)];
        }

        private void StartPattern(Pattern pattern)
        {
            _current = pattern;
            _last = pattern;
            switch (pattern)
            {
                case Pattern.Spiral:
                    _stepsLeft = _config.SpiralSteps;
                    _spiralAngle = Random.value * 360f;
                    _spiralTurn = Random.value < 0.5f ? -_config.SpiralStepDegrees : _config.SpiralStepDegrees;
                    break;
                case Pattern.Burst:
                    _stepsLeft = _config.BurstShots;
                    break;
                case Pattern.Laser:
                    _stepsLeft = _config.LaserVolleys;
                    break;
            }
        }

        private void NextStep(float interval)
        {
            _stepsLeft--;
            if (_stepsLeft <= 0)
                EndPattern();
            else
                _nextStepTime = Time.time + interval / SpeedUp;
        }

        private void EndPattern()
        {
            _current = Pattern.None;
            _nextStepTime = Time.time + _config.PauseDuration / SpeedUp;
        }

        private void FireSpiralStep()
        {
            int arms = _config.SpiralArms;
            for (int i = 0; i < arms; i++)
                _spiral.FireOnce(Quaternion.Euler(0f, _spiralAngle + i * 360f / arms, 0f) * Vector3.forward);
            _spiralAngle += _spiralTurn;
        }

        private void SpawnMinions()
        {
            _minions.Clear();
            int count = Random.Range(_config.MinMinions, Mathf.Max(_config.MinMinions, _config.MaxMinions) + 1);

            // To the player's left and right as seen from the boss, so none appears on top of the player.
            Vector3 side = Quaternion.Euler(0f, Random.value < 0.5f ? 90f : -90f, 0f) * AimDirection;
            for (int i = 0; i < count; i++)
            {
                Vector3 position = transform.position + Quaternion.Euler(0f, i * 360f / count, 0f) * side * MinionSpawnDistance;
                GameObject minion = Instantiate(_config.MinionPrefab, position, Quaternion.identity, transform.parent);
                minion.SetActive(true);
                foreach (IEnemyBehaviour behaviour in minion.GetComponents<IEnemyBehaviour>())
                    behaviour.SetTarget(_target);
                if (minion.TryGetComponent(out Health minionHealth))
                {
                    _minions.Add(minionHealth);
                    Summoned?.Invoke(minionHealth);
                }
            }
        }

        private bool AnyMinionAlive()
        {
            foreach (Health minion in _minions)
            {
                if (minion != null && !minion.IsDead)
                    return true;
            }
            return false;
        }

        private void OnDamaged(DamageInfo _)
        {
            if (_health.Current <= _health.Max * _config.SecondPhaseAt)
                _secondPhase = true;
        }

        private void OnDied()
        {
            foreach (Health minion in _minions)
            {
                if (minion != null && !minion.IsDead)
                    minion.TryTakeDamage(new DamageInfo(minion.Current, Vector3.zero, 0f, gameObject));
            }
            _minions.Clear();
        }

        private float SpeedUp => _secondPhase ? _config.SecondPhaseSpeedUp : 1f;
    }
}
