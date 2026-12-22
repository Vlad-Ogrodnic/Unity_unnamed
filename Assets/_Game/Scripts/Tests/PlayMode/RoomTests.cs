#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using Game.Combat;
using Game.Core;
using Game.Enemies;
using Game.Rooms;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    public class RoomTests
    {
        private const string SlimeRoom = "Assets/_Game/Prefabs/Rooms/Room_Puddles.prefab";

        private const string Slime = "Assets/_Game/Prefabs/Enemies/Enemy_Slime.prefab";

        private GameObject _boss;
        private Room _room;
        private GameObject _player;
        private HealthConfig _playerConfig;

        [TearDown]
        public void TearDown()
        {
            Object.Destroy(_player);
            Object.Destroy(_boss);
            Object.Destroy(_playerConfig);
            if (_room != null)
                Object.Destroy(_room.gameObject);
        }

        [UnityTest]
        public IEnumerator SlimeRoom_StaysLocked_UntilThePiecesDieToo()
        {
            _room = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(SlimeRoom)).GetComponent<Room>();
            CreatePlayer(_room.DropPoint);
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            Assert.That(_room.State, Is.EqualTo(Room.RoomState.Active));

            Health[] slimes = _room.Enemies.ToArray();
            KillAll(slimes);
            Assert.That(_room.State, Is.EqualTo(Room.RoomState.Active));
            Assert.That(_room.Enemies.Count, Is.EqualTo(slimes.Length * 3));

            yield return null;
            KillAll(_room.Enemies.Except(slimes).ToArray());
            Assert.That(_room.State, Is.EqualTo(Room.RoomState.Cleared));
        }

        [UnityTest]
        public IEnumerator BossMinions_DieWithTheBoss_IncludingTheirPieces()
        {
            _boss = new GameObject("Boss");
            var minions = new BossMinions();
            minions.Spawn(AssetDatabase.LoadAssetAtPath<GameObject>(Slime), Vector3.zero, _boss.transform, null, default);
            yield return null;
            Assert.That(minions.AnyAlive, Is.True);

            minions.KillAll(_boss);

            Assert.That(_boss.GetComponentsInChildren<Health>(true).Length, Is.EqualTo(3), "the Slime and its two pieces");
            Assert.That(_boss.GetComponentsInChildren<Health>(true).All(h => h.IsDead), Is.True);
        }

        private void CreatePlayer(Vector3 position)
        {
            _playerConfig = ScriptableObject.CreateInstance<HealthConfig>();
            _player = new GameObject("Player") { layer = LayerMask.NameToLayer("Player") };
            _player.SetActive(false);
            _player.transform.position = position;
            _player.AddComponent<Rigidbody>().isKinematic = true;
            var body = _player.AddComponent<CapsuleCollider>();
            body.height = 2f;
            body.center = Vector3.up;
            _player.AddComponent<Health>().Configure(_playerConfig, Team.Player);
            _player.SetActive(true);
        }

        private static void KillAll(Health[] enemies)
        {
            foreach (Health enemy in enemies)
                enemy.TryTakeDamage(new DamageInfo(999, Vector3.forward, 0f, null));
        }
    }
}
#endif
