using UnityEngine;

namespace UnicornJungle
{
    /// <summary>Progress saved on the device with PlayerPrefs.</summary>
    public static class SaveData
    {
        public static int Crystals
        {
            get { return PlayerPrefs.GetInt("crystals", 0); }
            set { PlayerPrefs.SetInt("crystals", Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static int UnlockedLevel
        {
            get { return PlayerPrefs.GetInt("unlocked", 0); }
            set { PlayerPrefs.SetInt("unlocked", value); PlayerPrefs.Save(); }
        }

        public static int SelectedSkin
        {
            get { return PlayerPrefs.GetInt("skin", 0); }
            set { PlayerPrefs.SetInt("skin", value); PlayerPrefs.Save(); }
        }

        public static bool Sound
        {
            get { return PlayerPrefs.GetInt("sound", 1) == 1; }
            set { PlayerPrefs.SetInt("sound", value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static int Best(int level)
        {
            return PlayerPrefs.GetInt("best" + level, 0);
        }

        public static void SetBest(int level, int score)
        {
            if (score > Best(level))
            {
                PlayerPrefs.SetInt("best" + level, score);
                PlayerPrefs.Save();
            }
        }

        public static bool OwnsSkin(int skin)
        {
            return skin == 0 || PlayerPrefs.GetInt("ownskin" + skin, 0) == 1;
        }

        public static void BuySkin(int skin)
        {
            PlayerPrefs.SetInt("ownskin" + skin, 1);
            PlayerPrefs.Save();
        }
    }
}
