using Game.Player;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public class InputBindingsTests
    {
        private GameControls _controls;
        private MemoryStore _store;
        private InputBindings _bindings;

        [SetUp]
        public void SetUp()
        {
            _controls = new GameControls();
            _store = new MemoryStore();
            _bindings = new InputBindings(_controls, _store);
        }

        // The generated Dispose() calls Object.Destroy, which is not allowed in Edit Mode.
        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_controls.asset);

        [Test]
        public void Rebind_KeyUsedByAnotherAction_SwapsTheKeys()
        {
            // Potion takes W, which is one part of the Move binding.
            _bindings.Rebind(BindableAction.Potion, "<Keyboard>/w");

            Assert.That(_controls.Gameplay.Potion.bindings[0].effectivePath, Is.EqualTo("<Keyboard>/w"));
            Assert.That(MoveUpPath(_controls), Is.EqualTo("<Keyboard>/q"));
        }

        [Test]
        public void SavedKeys_AreLoadedByNewInstance_UnsavedOnesAreNot()
        {
            _bindings.Rebind(BindableAction.MoveUp, "<Keyboard>/upArrow");
            _bindings.Save();
            _bindings.Rebind(BindableAction.Bomb, "<Mouse>/middleButton");

            var reloaded = new GameControls();
            try
            {
                _ = new InputBindings(reloaded, _store);

                Assert.That(MoveUpPath(reloaded), Is.EqualTo("<Keyboard>/upArrow"));
                Assert.That(reloaded.Gameplay.Bomb.bindings[0].effectivePath, Is.EqualTo("<Keyboard>/e"));
            }
            finally
            {
                Object.DestroyImmediate(reloaded.asset);
            }
        }

        // Binding 0 is the WASD composite itself; "up" is its first part.
        private static string MoveUpPath(GameControls controls) => controls.Gameplay.Move.bindings[1].effectivePath;

        private sealed class MemoryStore : IBindingStore
        {
            private string _json = "";

            public string Load() => _json;
            public void Save(string json) => _json = json;
        }
    }
}
