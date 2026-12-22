using System;
using Game.Run;
using Game.Saving;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>
    /// The Load Game screen: a used slot continues its run, an empty one starts a new run. A new run takes the
    /// first empty slot; when there is none, the player picks the run to replace.
    /// </summary>
    public sealed class LoadGameScreen : MonoBehaviour
    {
        [Serializable]
        private sealed class SlotView
        {
            [SerializeField] private Button _button;
            [SerializeField] private TMP_Text _description;

            public Button Button => _button;
            public TMP_Text Description => _description;
        }

        [Tooltip("In order, as many as SaveSlots.Count.")]
        [SerializeField] private SlotView[] _slots = Array.Empty<SlotView>();

        [SerializeField] private Button _newGame;

        [Tooltip("Must be in the build list.")]
        [SerializeField] private string _gameScene = "Game";

        private bool _replacing;

        private void Awake()
        {
            for (int i = 0; i < _slots.Length; i++)
            {
                int slot = i;
                _slots[i].Button.onClick.AddListener(() => OnSlotClicked(slot));
            }
            _newGame.onClick.AddListener(OnNewGameClicked);
        }

        private void OnEnable()
        {
            _replacing = false;
            Refresh();
        }

        /// <summary>Returns false if every slot is used. Also works while the screen is hidden.</summary>
        public bool TryStartNewRun()
        {
            int slot = SaveSlots.FirstEmpty();
            if (slot < 0)
                return false;
            StartNewRun(slot);
            return true;
        }

        public void AskWhichToReplace()
        {
            _replacing = true;
            Refresh();
        }

        private void OnNewGameClicked()
        {
            if (!TryStartNewRun())
                AskWhichToReplace();
        }

        private void OnSlotClicked(int slot)
        {
            if (_replacing || SaveSlots.IsEmpty(slot))
            {
                StartNewRun(slot);
                return;
            }
            if (!SaveSlots.TryLoad(slot, out RunSave save))
                return;
            SaveSession.Continue(slot, save);
            SceneLoader.Load(_gameScene);
        }

        private void StartNewRun(int slot)
        {
            SaveSession.StartNew(slot);
            SceneLoader.Load(_gameScene);
        }

        private void Refresh()
        {
            for (int i = 0; i < _slots.Length; i++)
                _slots[i].Description.text = _replacing ? "Click to replace this run" : Describe(i);
        }

        private static string Describe(int slot)
        {
            if (SaveSlots.IsEmpty(slot))
                return "Empty save slot";
            if (!SaveSlots.TryLoad(slot, out RunSave save))
                return "This save can't be read";
            TimeSpan time = TimeSpan.FromSeconds(save.Seconds);
            DateTime savedAt = new DateTime(save.SavedAt, DateTimeKind.Utc).ToLocalTime();
            return $"Floor {save.Floor} - {(int)time.TotalMinutes:00}:{time.Seconds:00} - {savedAt:dd/MM/yyyy HH:mm}";
        }
    }
}
