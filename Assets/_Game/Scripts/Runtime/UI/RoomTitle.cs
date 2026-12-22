using System;
using System.Collections.Generic;
using Game.Dungeon;
using Game.Rooms;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>
    /// Names a special room when the player walks in, e.g. "FORGE: Spend your coins". The explanation is
    /// shown on the first visit only; later just the name.
    /// </summary>
    public sealed class RoomTitle : MonoBehaviour
    {
        [Serializable]
        private struct Title
        {
            public RoomType Type;
            public string Name;
            public string Explanation;
            public Color Color;
        }

        [SerializeField] private FloorBuilder _floor;
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private Text _label;
        [SerializeField] private Title[] _titles = Array.Empty<Title>();

        [Tooltip("Seconds fully visible, then seconds to fade out.")]
        [SerializeField, Min(0f)] private float _duration = 2.5f;
        [SerializeField, Min(0.01f)] private float _fade = 0.6f;

        private readonly List<Room> _rooms = new List<Room>();
        private readonly HashSet<Room> _visited = new HashSet<Room>();
        private FloorLayout _layout;
        private float _timeLeft;

        private void Awake() => _group.alpha = 0f;

        private void OnEnable() => _floor.FloorBuilt += OnFloorBuilt;

        private void OnDisable()
        {
            _floor.FloorBuilt -= OnFloorBuilt;
            Unsubscribe();
        }

        private void Update()
        {
            if (_timeLeft <= 0f)
                return;
            _timeLeft -= Time.deltaTime;
            _group.alpha = Mathf.Clamp01(_timeLeft / _fade);
        }

        private void OnFloorBuilt(FloorLayout layout, IReadOnlyList<Room> rooms)
        {
            Unsubscribe();
            _layout = layout;
            _rooms.AddRange(rooms);
            foreach (Room room in _rooms)
                room.PlayerEntered += OnPlayerEntered;
        }

        private void OnPlayerEntered(Room room, Transform _)
        {
            // Walking on into another room also takes the old title away.
            _timeLeft = 0f;
            _group.alpha = 0f;

            RoomType type = _layout.Rooms[_rooms.IndexOf(room)].Type;
            foreach (Title title in _titles)
            {
                if (title.Type != type)
                    continue;
                _label.text = _visited.Add(room) ? $"{title.Name}: {title.Explanation}" : title.Name;
                _label.color = title.Color;
                _group.alpha = 1f;
                _timeLeft = _duration + _fade;
                return;
            }
        }

        private void Unsubscribe()
        {
            foreach (Room room in _rooms)
            {
                if (room != null)
                    room.PlayerEntered -= OnPlayerEntered;
            }
            _rooms.Clear();
            _visited.Clear();
        }
    }
}
