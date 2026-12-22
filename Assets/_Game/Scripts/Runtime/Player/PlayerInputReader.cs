using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Player
{
    /// <summary>
    /// The only place that reads gameplay input. Other components read its values
    /// and events and never touch input directly. Uses the player's saved keys (<see cref="InputBindings"/>).
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public sealed class PlayerInputReader : MonoBehaviour
    {
        private GameControls _controls;
        private InputBindings _bindings;

        public Vector2 Move { get; private set; }
        public Vector2 AimScreenPosition { get; private set; }
        public bool FireHeld { get; private set; }

        /// <summary>Display name of the key currently bound to Interact, e.g. "F".</summary>
        public string InteractKeyName { get; private set; }

        public event Action MeleePressed;
        public event Action BombPressed;
        public event Action BombReleased;
        public event Action PotionPressed;
        public event Action InteractPressed;
        public event Action DashPressed;
        public event Action PausePressed;
        public event Action InventoryPressed;

        private void Awake()
        {
            _controls = new GameControls();
            _bindings = new InputBindings(_controls, new PlayerPrefsBindingStore());
            InteractKeyName = _bindings.GetKeyName(BindableAction.Interact);
        }

        /// <summary>Display name of the key currently bound to an action, e.g. "Q" or "LMB".</summary>
        public string GetKeyName(BindableAction action) => _bindings.GetKeyName(action);

        private void OnEnable()
        {
            GameControls.GameplayActions gameplay = _controls.Gameplay;
            gameplay.Melee.performed += OnMelee;
            gameplay.Bomb.performed += OnBombPressed;
            gameplay.Bomb.canceled += OnBombReleased;
            gameplay.Potion.performed += OnPotion;
            gameplay.Interact.performed += OnInteract;
            gameplay.Dash.performed += OnDash;
            gameplay.Pause.performed += OnPause;
            gameplay.Inventory.performed += OnInventory;
            gameplay.Enable();
        }

        private void OnDisable()
        {
            // Disabled only after unsubscribing: it reports held keys as released, which would throw a bomb.
            GameControls.GameplayActions gameplay = _controls.Gameplay;
            gameplay.Melee.performed -= OnMelee;
            gameplay.Bomb.performed -= OnBombPressed;
            gameplay.Bomb.canceled -= OnBombReleased;
            gameplay.Potion.performed -= OnPotion;
            gameplay.Interact.performed -= OnInteract;
            gameplay.Dash.performed -= OnDash;
            gameplay.Pause.performed -= OnPause;
            gameplay.Inventory.performed -= OnInventory;
            gameplay.Disable();

            Move = Vector2.zero;
            FireHeld = false;
        }

        private void OnDestroy()
        {
            _bindings?.Dispose();
        }

        private void Update()
        {
            GameControls.GameplayActions gameplay = _controls.Gameplay;
            Move = Vector2.ClampMagnitude(gameplay.Move.ReadValue<Vector2>(), 1f);
            AimScreenPosition = gameplay.Aim.ReadValue<Vector2>();
            FireHeld = gameplay.Fire.IsPressed();
        }

        private void OnMelee(InputAction.CallbackContext _) => MeleePressed?.Invoke();
        private void OnBombPressed(InputAction.CallbackContext _) => BombPressed?.Invoke();
        private void OnBombReleased(InputAction.CallbackContext _) => BombReleased?.Invoke();
        private void OnPotion(InputAction.CallbackContext _) => PotionPressed?.Invoke();
        private void OnInteract(InputAction.CallbackContext _) => InteractPressed?.Invoke();
        private void OnDash(InputAction.CallbackContext _) => DashPressed?.Invoke();
        private void OnPause(InputAction.CallbackContext _) => PausePressed?.Invoke();
        private void OnInventory(InputAction.CallbackContext _) => InventoryPressed?.Invoke();
    }
}
