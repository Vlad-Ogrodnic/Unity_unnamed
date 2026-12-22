using UnityEngine;

namespace Game.Player
{
    public sealed class PlayerPrefsBindingStore : IBindingStore
    {
        private const string Key = "Controls.BindingOverrides";

        public string Load() => PlayerPrefs.GetString(Key, "");

        public void Save(string json)
        {
            PlayerPrefs.SetString(Key, json);
            PlayerPrefs.Save();
        }
    }
}
