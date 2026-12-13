using UnityEngine;
using UnityEngine.UI;

public class LeaderboardPanel : MenuPanel
{
    public Text totalDistanceText;
    public Text bestDistanceText;
    public Text totalCoinsText;
    public Text bestRunCoinsText;

    void OnEnable()
    {
        totalDistanceText.text = PlayerProfile.TotalDistance.ToString("N0") + " m";
        bestDistanceText.text = PlayerProfile.BestDistance.ToString("N0") + " m";
        totalCoinsText.text = PlayerProfile.TotalEarnedCoins.ToString("N0");
        bestRunCoinsText.text = PlayerProfile.BestRunCoins.ToString("N0");
    }
}
