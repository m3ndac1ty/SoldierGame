using UnityEngine;

namespace SoldierGame.Upgrades
{
    /// <summary>
    /// Thin persistence layer over PlayerPrefs. Everything the game needs to remember
    /// between sessions (coins, upgrade levels, progress) funnels through here so the
    /// storage backend can be swapped later without touching gameplay code.
    /// </summary>
    public static class SaveManager
    {
        private const string CoinsKey = "sg_coins";
        private const string LevelKey = "sg_level";
        private const string UpgradePrefix = "sg_upg_";

        public static int GetCoins() => PlayerPrefs.GetInt(CoinsKey, 0);
        public static void SetCoins(int value)
        {
            PlayerPrefs.SetInt(CoinsKey, Mathf.Max(0, value));
            PlayerPrefs.Save();
        }

        public static int GetLevelIndex() => PlayerPrefs.GetInt(LevelKey, 0);
        public static void SetLevelIndex(int index)
        {
            PlayerPrefs.SetInt(LevelKey, Mathf.Max(0, index));
            PlayerPrefs.Save();
        }

        public static int GetUpgradeLevel(UpgradeType type) =>
            PlayerPrefs.GetInt(UpgradePrefix + type, 0);

        public static void SetUpgradeLevel(UpgradeType type, int level)
        {
            PlayerPrefs.SetInt(UpgradePrefix + type, Mathf.Max(0, level));
            PlayerPrefs.Save();
        }

        /// <summary>Wipes all saved data (handy for testing).</summary>
        public static void ResetAll()
        {
            PlayerPrefs.DeleteKey(CoinsKey);
            PlayerPrefs.DeleteKey(LevelKey);
            foreach (UpgradeType t in System.Enum.GetValues(typeof(UpgradeType)))
                PlayerPrefs.DeleteKey(UpgradePrefix + t);
            PlayerPrefs.Save();
        }
    }
}
