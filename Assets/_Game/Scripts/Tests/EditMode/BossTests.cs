using System.Collections.Generic;
using Game.Core;
using Game.Dungeon;
using Game.Enemies;
using Game.Rooms;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public class BossTests
    {
        private readonly List<Object> _created = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (Object obj in _created)
                Object.DestroyImmediate(obj);
            _created.Clear();
        }

        [Test]
        public void BossRoom_FollowsTheFloorsList_AndIsRandomButRepeatableOtherwise()
        {
            Room warden = CreateRoom("Warden");
            Room tower = CreateRoom("Tower");
            var catalog = Create<RoomCatalog>();
            var catalogData = new SerializedObject(catalog);
            SetRooms(catalogData.FindProperty("_bossRooms"), warden, tower);
            catalogData.ApplyModifiedPropertiesWithoutUndo();

            // Floor 3 has no entry on purpose: it may have any boss.
            var config = Create<FloorGenerationConfig>();
            var configData = new SerializedObject(config);
            SerializedProperty floors = configData.FindProperty("_bossesPerFloor");
            floors.arraySize = 2;
            SetRooms(floors.GetArrayElementAtIndex(0).FindPropertyRelative("Rooms"), warden);
            SetRooms(floors.GetArrayElementAtIndex(1).FindPropertyRelative("Rooms"), tower);
            configData.ApplyModifiedPropertiesWithoutUndo();

            var onThirdFloor = new HashSet<Room>();
            for (int seed = 1; seed <= 30; seed++)
            {
                Assert.That(Pick(catalog, config, 1, seed), Is.SameAs(warden));
                Assert.That(Pick(catalog, config, 2, seed), Is.SameAs(tower));
                Room third = Pick(catalog, config, 3, seed);
                Assert.That(Pick(catalog, config, 3, seed), Is.SameAs(third), "same seed, same boss");
                onThirdFloor.Add(third);
            }
            Assert.That(onThirdFloor, Is.EquivalentTo(new[] { warden, tower }));
        }

        [Test]
        public void ClosedTower_BlocksEveryHit()
        {
            Health health = CreateTower(closedDuration: 5f, openDuration: 0f);
            int blocked = 0;
            health.Blocked += _ => blocked++;

            Assert.That(health.TryTakeDamage(Hit(10, DamageKind.Ranged)), Is.False);
            Assert.That(health.TryTakeDamage(Hit(30, DamageKind.Melee)), Is.False);
            Assert.That(health.Current, Is.EqualTo(health.Max));
            Assert.That(blocked, Is.EqualTo(2));
        }

        [Test]
        public void OpenTower_TakesDamage_AndDoubleFromMelee()
        {
            Health health = CreateTower(closedDuration: 0f, openDuration: 5f);

            health.TryTakeDamage(Hit(10, DamageKind.Ranged));
            Assert.That(health.Current, Is.EqualTo(health.Max - 10));
            health.TryTakeDamage(Hit(30, DamageKind.Melee));
            Assert.That(health.Current, Is.EqualTo(health.Max - 70));
        }

        [TestCase(0f, TowerArmor.ArmorState.Closed)]
        [TestCase(4.5f, TowerArmor.ArmorState.Opening)]
        [TestCase(5.1f, TowerArmor.ArmorState.Open)]
        [TestCase(7.6f, TowerArmor.ArmorState.Closed)]
        [TestCase(12.6f, TowerArmor.ArmorState.Open)]
        public void Tower_WarnsBeforeOpening_AndKeepsCycling(float elapsed, TowerArmor.ArmorState expected)
        {
            Assert.That(TowerArmor.StateAt(elapsed, 5f, 0.8f, 2.5f), Is.EqualTo(expected));
        }

        private static Room Pick(RoomCatalog catalog, FloorGenerationConfig config, int floor, int seed) =>
            catalog.PickBoss(config.BossRoomsFor(floor), Vector2Int.one, new System.Random(seed), floor);

        private static DamageInfo Hit(int amount, DamageKind kind) => new DamageInfo(amount, Vector3.forward, 0f, null, kind);

        private Health CreateTower(float closedDuration, float openDuration)
        {
            var config = Create<TowerConfig>();
            var configData = new SerializedObject(config);
            configData.FindProperty("_maxHealth").intValue = 500;
            configData.FindProperty("_closedDuration").floatValue = closedDuration;
            configData.FindProperty("_openDuration").floatValue = openDuration;
            configData.ApplyModifiedPropertiesWithoutUndo();

            var tower = new GameObject("Tower");
            _created.Add(tower);
            var armorData = new SerializedObject(tower.AddComponent<TowerArmor>());
            armorData.FindProperty("_config").objectReferenceValue = config;
            armorData.ApplyModifiedPropertiesWithoutUndo();
            var health = tower.AddComponent<Health>();
            health.Configure(config, Team.Enemy);
            return health;
        }

        private Room CreateRoom(string name)
        {
            var room = new GameObject(name);
            _created.Add(room);
            return room.AddComponent<Room>();
        }

        private T Create<T>() where T : ScriptableObject
        {
            T asset = ScriptableObject.CreateInstance<T>();
            _created.Add(asset);
            return asset;
        }

        private static void SetRooms(SerializedProperty array, params Room[] rooms)
        {
            array.arraySize = rooms.Length;
            for (int i = 0; i < rooms.Length; i++)
                array.GetArrayElementAtIndex(i).objectReferenceValue = rooms[i];
        }
    }
}
