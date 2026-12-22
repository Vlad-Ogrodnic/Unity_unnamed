using System;
using System.Collections.Generic;
using Game.Items;
using UnityEngine;

namespace Game.Saving
{
    /// <summary>Everything needed to continue a run, as written to disk. Plain data, so its fields are public.</summary>
    [Serializable]
    public sealed class RunSave
    {
        public const int CurrentVersion = 1;

        public int Version = CurrentVersion;

        /// <summary>UTC, in <see cref="DateTime.Ticks"/>.</summary>
        public long SavedAt;

        public int Floor = 1;
        public int Seed;

        /// <summary>The rooms the seed gave. If the game has changed since, they differ and the floor starts over.</summary>
        public List<string> RoomNames = new List<string>();

        public List<VisitedRoom> Rooms = new List<VisitedRoom>();
        public int StairsRoom = -1;
        public Vector3 PlayerPosition;

        public int Health;
        public int Coins;
        public int Potions;
        public int Bombs;
        public List<string> Items = new List<string>();
        public List<BoughtUpgrade> Upgrades = new List<BoughtUpgrade>();

        public float Seconds;
        public int EnemiesDefeated;
        public int RoomsCleared;
        public int DamageDealt;

        [Serializable]
        public sealed class VisitedRoom
        {
            public int Index;

            /// <summary>False = left in the middle of its fight, which starts over.</summary>
            public bool Cleared;

            public List<int> BrokenObstacles = new List<int>();
            public List<DroppedPickup> Pickups = new List<DroppedPickup>();

            /// <summary>Items on offer, so that loading doesn't roll new ones. Empty once one was taken.</summary>
            public List<string> Offer = new List<string>();
        }

        [Serializable]
        public sealed class DroppedPickup
        {
            public PickupKind Kind;
            public int Amount;
            public Vector3 Position;
        }

        [Serializable]
        public sealed class BoughtUpgrade
        {
            public string Name;
            public int Times;
        }
    }
}
