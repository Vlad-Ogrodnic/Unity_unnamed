using UnityEngine;

namespace Game.Feedback
{
    /// <summary>The player's choices about on-screen feedback, kept between sessions.</summary>
    public static class FeedbackSettings
    {
        private const string DamageNumbersKey = "Gameplay.DamageNumbers";

        public static bool ShowDamageNumbers
        {
            get => PlayerPrefs.GetInt(DamageNumbersKey, 1) != 0;
            set
            {
                PlayerPrefs.SetInt(DamageNumbersKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }
    }
}
