using System.IO;
using Game.Items;
using Game.Saving;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>The save files, in a temporary folder.</summary>
    public sealed class SaveSlotsTests
    {
        private string _folder;

        [SetUp]
        public void SetUp()
        {
            _folder = Path.Combine(Application.temporaryCachePath, "SaveSlotsTests");
            if (Directory.Exists(_folder))
                Directory.Delete(_folder, true);
            SaveSlots.Folder = _folder;
        }

        [TearDown]
        public void TearDown()
        {
            SaveSlots.Folder = null;
            if (Directory.Exists(_folder))
                Directory.Delete(_folder, true);
        }

        [Test]
        public void ASavedRun_ComesBackWhole()
        {
            var room = new RunSave.VisitedRoom { Index = 3, Cleared = true };
            room.BrokenObstacles.Add(2);
            room.Offer.Add("Item_Scope");
            room.Pickups.Add(new RunSave.DroppedPickup { Kind = PickupKind.Coins, Amount = 4, Position = new Vector3(1.5f, 0f, -2f) });
            var save = new RunSave { Floor = 2, Seed = -77, StairsRoom = 3, Health = 1, Coins = 12 };
            save.Rooms.Add(room);
            save.Upgrades.Add(new RunSave.BoughtUpgrade { Name = "Upgrade_Vitality", Times = 2 });

            SaveSlots.Write(1, new RunSave());
            SaveSlots.Write(1, save);

            Assert.That(SaveSlots.TryLoad(1, out RunSave loaded), Is.True);
            Assert.That(JsonUtility.ToJson(loaded), Is.EqualTo(JsonUtility.ToJson(save)));
            Assert.That(loaded.Rooms[0].Pickups[0].Amount, Is.EqualTo(4));
            Assert.That(SaveSlots.FirstEmpty(), Is.EqualTo(0));
        }

        [Test]
        public void ADamagedOrOldSave_IsNotLoaded_ButKeepsItsSlot()
        {
            Directory.CreateDirectory(_folder);
            File.WriteAllText(Path.Combine(_folder, "slot1.json"), "{ \"Floor\": 2, ");
            SaveSlots.Write(1, new RunSave { Version = RunSave.CurrentVersion + 1 });

            Assert.That(SaveSlots.TryLoad(0, out _), Is.False);
            Assert.That(SaveSlots.TryLoad(1, out _), Is.False);
            Assert.That(SaveSlots.FirstEmpty(), Is.EqualTo(2), "a new run must not overwrite them silently");
        }
    }
}
