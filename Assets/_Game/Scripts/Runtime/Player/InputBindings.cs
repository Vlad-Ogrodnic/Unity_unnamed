using System;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Game.Player
{
    /// <summary>
    /// The keys bound to the gameplay actions: names for the UI, rebinding, saving. Loads the saved keys
    /// when created. Changes stay in memory until <see cref="Save"/>. Together with
    /// <see cref="PlayerInputReader"/>, the only code that knows the Input System.
    /// </summary>
    public sealed class InputBindings : IDisposable
    {
        private readonly GameControls _controls;
        private readonly IBindingStore _store;

        private InputActionRebindingExtensions.RebindingOperation _operation;
        private ButtonControl _capturedButton;

        /// <summary>For menus: works on its own copy of the controls, which never reads gameplay input.</summary>
        public InputBindings() : this(new GameControls(), new PlayerPrefsBindingStore())
        {
        }

        /// <summary>Takes ownership of <paramref name="controls"/>: <see cref="Dispose"/> also disposes them.</summary>
        public InputBindings(GameControls controls, IBindingStore store)
        {
            _controls = controls;
            _store = store;
            RestoreSaved();
        }

        /// <summary>
        /// True from <see cref="StartRebind"/> until the player has pressed and released the new key (or
        /// cancelled). Waiting for the release keeps that press from also clicking something in the menu.
        /// </summary>
        public bool IsRebinding =>
            _operation != null ||
            (_capturedButton != null && _capturedButton.device.added && _capturedButton.isPressed);

        /// <summary>Short display name of the bound key on the player's keyboard layout, e.g. "F" or "LMB".</summary>
        public string GetKeyName(BindableAction bindable)
        {
            (InputAction action, int index) = Find(bindable);
            return action.GetBindingDisplayString(index);
        }

        /// <summary>Binds the next key or mouse button pressed. Esc cancels.</summary>
        public void StartRebind(BindableAction bindable)
        {
            CancelRebind();
            _capturedButton = null;
            // Presses are not hidden from the rest of the input, so the UI sees the press and its release
            // together, while the menu still blocks clicks.
            _operation = new InputActionRebindingExtensions.RebindingOperation()
                .WithExpectedControlType("Button")
                .WithControlsHavingToMatchPath("<Keyboard>")
                .WithControlsHavingToMatchPath("<Mouse>")
                .WithControlsExcluding("<Keyboard>/anyKey")
                .WithControlsExcluding("<Mouse>/press")
                .WithCancelingThrough("<Keyboard>/escape")
                .OnApplyBinding((operation, path) =>
                {
                    _capturedButton = operation.selectedControl as ButtonControl;
                    Rebind(bindable, path);
                })
                .OnComplete(_ => EndOperation())
                .OnCancel(_ => EndOperation());
            _operation.Start();
        }

        public void CancelRebind() => _operation?.Cancel();

        /// <summary>
        /// Binds a control path, e.g. "&lt;Keyboard&gt;/g". If another action already uses it, that action
        /// gets the old key in exchange, so no key does two things and no action is left without one.
        /// </summary>
        public void Rebind(BindableAction bindable, string path)
        {
            (InputAction action, int index) = Find(bindable);
            string oldPath = action.bindings[index].effectivePath;

            foreach (InputAction other in _controls.Gameplay.Get().actions)
            {
                for (int i = 0; i < other.bindings.Count; i++)
                {
                    if (string.Equals(other.bindings[i].effectivePath, path, StringComparison.OrdinalIgnoreCase))
                        other.ApplyBindingOverride(i, oldPath);
                }
            }

            action.ApplyBindingOverride(index, path);
        }

        public void ResetToDefaults() => _controls.RemoveAllBindingOverrides();

        public void Save() => _store.Save(_controls.SaveBindingOverridesAsJson());

        /// <summary>Drops unsaved changes.</summary>
        public void RestoreSaved()
        {
            _controls.RemoveAllBindingOverrides();
            _controls.LoadBindingOverridesFromJson(_store.Load());
        }

        public void Dispose()
        {
            CancelRebind();
            _controls.Dispose();
        }

        private void EndOperation()
        {
            _operation.Dispose();
            _operation = null;
        }

        private (InputAction action, int index) Find(BindableAction bindable)
        {
            GameControls.GameplayActions gameplay = _controls.Gameplay;
            switch (bindable)
            {
                case BindableAction.MoveUp: return (gameplay.Move, MovePartIndex("up"));
                case BindableAction.MoveDown: return (gameplay.Move, MovePartIndex("down"));
                case BindableAction.MoveLeft: return (gameplay.Move, MovePartIndex("left"));
                case BindableAction.MoveRight: return (gameplay.Move, MovePartIndex("right"));
                case BindableAction.Fire: return (gameplay.Fire, 0);
                case BindableAction.Melee: return (gameplay.Melee, 0);
                case BindableAction.Potion: return (gameplay.Potion, 0);
                case BindableAction.Bomb: return (gameplay.Bomb, 0);
                case BindableAction.Interact: return (gameplay.Interact, 0);
                case BindableAction.Inventory: return (gameplay.Inventory, 0);
                default: throw new ArgumentOutOfRangeException(nameof(bindable), bindable, null);
            }
        }

        private int MovePartIndex(string part) =>
            _controls.Gameplay.Move.bindings.IndexOf(binding => binding.isPartOfComposite && binding.name == part);
    }
}
