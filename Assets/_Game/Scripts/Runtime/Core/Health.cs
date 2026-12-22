using System;
using UnityEngine;

namespace Game.Core
{
    /// <summary>Hit points for the player, enemies and anything else that can be hit.</summary>
    [DisallowMultipleComponent]
    public sealed class Health : MonoBehaviour, IDamageable
    {
        [SerializeField] private HealthConfig _config;
        [SerializeField] private Team _team;

        private HealthState _state;
        private IDamageModifier _damageModifier;

        /// <summary>A hit got through. Carries the damage after any <see cref="IDamageModifier"/>.</summary>
        public event Action<DamageInfo> Damaged;

        /// <summary>A hit was stopped completely by the object's <see cref="IDamageModifier"/>. Carries the original hit.</summary>
        public event Action<DamageInfo> Blocked;

        public event Action<int> Healed;
        public event Action Died;
        public event Action MaxChanged;

        public Team Team => _team;
        public int Current => State.Current;
        public int Max => State.Max;
        public bool IsDead => State.IsDead;
        public bool IsInvulnerable => State.IsInvulnerable(Time.time);

        private HealthState State =>
            _state ?? throw new InvalidOperationException($"{name}: Health has no config. Assign one or call Configure().");

        private void Awake()
        {
            _damageModifier = GetComponent<IDamageModifier>();
            if (_config != null)
                Configure(_config, _team);
        }

        /// <summary>Sets the config and team and restores full health. For objects built from code (spawners, tests).</summary>
        public void Configure(HealthConfig config, Team team)
        {
            _config = config != null ? config : throw new ArgumentNullException(nameof(config));
            _team = team;
            _damageModifier = GetComponent<IDamageModifier>();
            _state = new HealthState(config.MaxHealth, config.InvulnerabilityDuration);
        }

        public bool TryTakeDamage(in DamageInfo damage)
        {
            DamageInfo applied = damage;
            if (_damageModifier != null && damage.Amount > 0 && !IsDead && !IsInvulnerable)
            {
                int amount = _damageModifier.ModifyDamage(damage);
                if (amount <= 0)
                {
                    Blocked?.Invoke(damage);
                    return false;
                }
                applied = new DamageInfo(amount, damage.Direction, damage.KnockbackForce, damage.Source, damage.Kind);
            }

            if (!State.TryDamage(applied.Amount, Time.time, out bool died))
                return false;

            Damaged?.Invoke(applied);
            if (died)
                Died?.Invoke();
            return true;
        }

        /// <summary>For continuing a saved run.</summary>
        public void Restore(int current)
        {
            State.Restore(current);
            MaxChanged?.Invoke();
        }

        /// <summary>Dies no matter what protects it.</summary>
        public void Kill()
        {
            if (IsDead)
                return;
            State.TryDamage(Current, float.PositiveInfinity, out _);
            Died?.Invoke();
        }

        /// <summary>Changes the maximum (e.g. a max HP item). Doesn't heal.</summary>
        public void SetMax(int max)
        {
            State.SetMax(max);
            MaxChanged?.Invoke();
        }

        public int Heal(int amount)
        {
            int healed = State.Heal(amount);
            if (healed > 0)
                Healed?.Invoke(healed);
            return healed;
        }
    }
}
