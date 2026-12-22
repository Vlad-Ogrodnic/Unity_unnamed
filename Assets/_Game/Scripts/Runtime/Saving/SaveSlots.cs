using System;
using System.IO;
using UnityEngine;

namespace Game.Saving
{
    /// <summary>The save files, one run per slot. Slots are numbered from 0.</summary>
    public static class SaveSlots
    {
        public const int Count = 6;

        private static string _folder;

        /// <summary>Tests point it somewhere else, so they never touch the player's saves.</summary>
        public static string Folder
        {
            get => _folder ?? Path.Combine(Application.persistentDataPath, "Saves");
            set => _folder = value;
        }

        public static bool IsEmpty(int slot) => !File.Exists(PathOf(slot));

        /// <summary>The first slot without a file, or -1.</summary>
        public static int FirstEmpty()
        {
            for (int slot = 0; slot < Count; slot++)
            {
                if (IsEmpty(slot))
                    return slot;
            }
            return -1;
        }

        /// <summary>Returns false if the slot is empty, damaged or from another version of the save format.</summary>
        public static bool TryLoad(int slot, out RunSave save)
        {
            save = null;
            if (IsEmpty(slot))
                return false;
            try
            {
                save = JsonUtility.FromJson<RunSave>(File.ReadAllText(PathOf(slot)));
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is ArgumentException)
            {
                return false;
            }
            if (save != null && save.Version == RunSave.CurrentVersion)
                return true;
            save = null;
            return false;
        }

        public static void Write(int slot, RunSave save)
        {
            string path = PathOf(slot), unfinished = path + ".tmp";
            try
            {
                Directory.CreateDirectory(Folder);
                // Written next to the old save first, so a crash halfway doesn't ruin it.
                File.WriteAllText(unfinished, JsonUtility.ToJson(save));
                if (File.Exists(path))
                    File.Replace(unfinished, path, null);
                else
                    File.Move(unfinished, path);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                Debug.LogWarning($"The run could not be saved: {e.Message}");
            }
        }

        public static void Delete(int slot)
        {
            try
            {
                File.Delete(PathOf(slot));
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                Debug.LogWarning($"The save could not be deleted: {e.Message}");
            }
        }

        private static string PathOf(int slot) => Path.Combine(Folder, $"slot{slot + 1}.json");
    }
}
