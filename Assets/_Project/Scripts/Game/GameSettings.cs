using Solo.MOST_IN_ONE;
using UnityEngine;

public static class GameSettings
{
    public static bool SoundOn
    {
        get { return PlayerPrefs.GetInt("Settings.Sound", 1) == 1; }
        set
        {
            PlayerPrefs.SetInt("Settings.Sound", value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

    public static bool HapticsOn
    {
        get { return MOST_HapticFeedback.HapticsEnabled; }
        set { MOST_HapticFeedback.HapticsEnabled = value; }
    }
}
