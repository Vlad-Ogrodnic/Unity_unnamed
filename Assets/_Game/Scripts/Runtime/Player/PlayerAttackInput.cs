using Game.Combat;
using Game.Core;
using UnityEngine;

namespace Game.Player
{
    /// <summary>Connects player input to the attacks, which themselves know nothing about input.</summary>
    [DefaultExecutionOrder(-40)]
    public sealed class PlayerAttackInput : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader _input;
        [SerializeField] private RangedAttack _ranged;
        [SerializeField] private MeleeAttack _melee;

        private void OnEnable() => _input.MeleePressed += OnMeleePressed;

        private void OnDisable()
        {
            _input.MeleePressed -= OnMeleePressed;
            if (_ranged != null)
                _ranged.TriggerHeld = false;
        }

        private void Update()
        {
            // No attacks while the game is paused or ended.
            _ranged.TriggerHeld = _input.FireHeld && !GameTime.BlocksInput;
        }

        private void OnMeleePressed()
        {
            if (!GameTime.BlocksInput)
                _melee.TryAttack();
        }
    }
}
