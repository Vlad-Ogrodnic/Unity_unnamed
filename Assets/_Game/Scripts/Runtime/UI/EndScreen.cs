using System;
using Game.Core;
using Game.Player;
using Game.Run;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>
    /// End of the run (GDD ch. 10): "Victory" or "You died", the floor reached, the run's
    /// stats, Restart / Main menu.
    /// Works with a <see cref="RunManager"/>, or only with the player's Health in test scenes.
    /// </summary>
    public sealed class EndScreen : MonoBehaviour
    {
        [Tooltip("Optional: gives victory and the floor reached.")]
        [SerializeField] private RunManager _run;

        [Tooltip("Optional: gives the run time, enemies, rooms and damage.")]
        [SerializeField] private RunStats _stats;

        [Tooltip("Optional: gives the number of items taken.")]
        [SerializeField] private PlayerItems _items;

        [Tooltip("Optional: gives the number of Forge upgrades bought.")]
        [SerializeField] private PlayerUpgrades _upgrades;

        [Tooltip("Used when there is no RunManager (sandbox scenes): shows the screen on death.")]
        [SerializeField] private Health _player;

        [SerializeField] private RunConfig _config;
        [SerializeField] private GameObject _panel;
        [SerializeField] private Text _title;
        [SerializeField] private Text _details;
        [SerializeField] private Button _restart;
        [SerializeField] private Button _mainMenu;

        [SerializeField] private string _victoryTitle = "Victory";

        [Tooltip("Shows the floor reached and the run's stats. Off in the tutorial, which has no floors.")]
        [SerializeField] private bool _showFloorReached = true;

        private void Awake()
        {
            _panel.SetActive(false);
            _restart.onClick.AddListener(SceneLoader.ReloadCurrent);
            _mainMenu.onClick.AddListener(() => SceneLoader.Load(_config.MainMenuScene));
            _mainMenu.gameObject.SetActive(_config != null && !string.IsNullOrEmpty(_config.MainMenuScene));
        }

        private void OnEnable()
        {
            if (_run != null)
                _run.RunEnded += Show;
            else if (_player != null)
                _player.Died += OnPlayerDied;
        }

        private void OnDisable()
        {
            if (_run != null)
                _run.RunEnded -= Show;
            if (_player != null)
                _player.Died -= OnPlayerDied;
        }

        private void OnPlayerDied() => Show(false);

        private void Show(bool victory)
        {
            _title.text = victory ? _victoryTitle : "You died";
            _details.text = _run != null && _showFloorReached ? Details() : "";
            _panel.SetActive(true);
            GameTime.Freeze(this);
        }

        private string Details()
        {
            string floor = $"Floor reached: {_run.CurrentFloor} / {_run.FloorCount}";
            if (_stats == null)
                return floor;
            // Minutes go on past 59, there are no hours.
            TimeSpan time = _stats.Duration;
            string details = $"{floor}\nTime: {(int)time.TotalMinutes:00}:{time.Seconds:00}"
                + $"\nRooms cleared: {_stats.RoomsCleared}\nEnemies defeated: {_stats.EnemiesDefeated}"
                + $"\nDamage dealt: {_stats.DamageDealt}";
            if (_items != null && _upgrades != null)
                details += $"\nItems: {_items.Owned.Count}   Forge upgrades: {UpgradesBought()}";
            return details;
        }

        private int UpgradesBought()
        {
            int total = 0;
            foreach (int times in _upgrades.Purchases.Values)
                total += times;
            return total;
        }
    }
}
