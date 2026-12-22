using System;
using System.Collections.Generic;
using Game.Dungeon;
using Game.Rooms;
using UnityEngine;

namespace Game.Tutorial
{
    /// <summary>The tutorial's rooms from west to east, each with one lesson, and the texts shown in them.</summary>
    [CreateAssetMenu(menuName = "Game/Tutorial Config", fileName = "TutorialConfig")]
    public sealed class TutorialConfig : ScriptableObject
    {
        [Serializable]
        public sealed class Step
        {
            [Tooltip("One or two lines. Keys are written as {Fire}, {Potion}... (names from BindableAction) or {Move} for all four.")]
            [SerializeField, TextArea] private string _text = "";

            [Tooltip("What the player does to get to the next text. The last text stays.")]
            [SerializeField] private TutorialGoal _goal;

            public string Text => _text;
            public TutorialGoal Goal => _goal;
        }

        [Serializable]
        public sealed class Lesson
        {
            [SerializeField] private Room _room;

            [Tooltip("For the map, the door frames and the end: the stairs appear when every Combat room is cleared.")]
            [SerializeField] private RoomType _type = RoomType.Start;

            [Tooltip("The enemies only stand there as targets.")]
            [SerializeField] private bool _passiveEnemies;

            [Tooltip("HP the player starts this lesson with (at most max HP). 0 = unchanged.")]
            [SerializeField, Min(0)] private int _startHealth;

            [Tooltip("The player gets coins until they have this many. 0 = none.")]
            [SerializeField, Min(0)] private int _startCoins;

            [SerializeField] private Step[] _steps = Array.Empty<Step>();

            public Room Room => _room;
            public RoomType Type => _type;
            public bool PassiveEnemies => _passiveEnemies;
            public int StartHealth => _startHealth;
            public int StartCoins => _startCoins;
            public IReadOnlyList<Step> Steps => _steps;
        }

        [SerializeField] private Lesson[] _lessons = Array.Empty<Lesson>();

        [Tooltip("Seconds a text without an action stays before the next one.")]
        [SerializeField, Min(0f)] private float _readDuration = 7f;

        [Tooltip("How far (m) the player must get from where they started to have learned to move.")]
        [SerializeField, Min(0f)] private float _moveDistance = 1.5f;

        public IReadOnlyList<Lesson> Lessons => _lessons;
        public float ReadDuration => _readDuration;
        public float MoveDistance => _moveDistance;
    }
}
