using UnityEngine;
using UnityEngine.UI;

public class GameOverPanel : MonoBehaviour
{
    public Text causeText;
    public Text distanceText;
    public Text coinsText;
    public Text bestText;

    [HideInInspector] public GameManager gameManager;

    public void ShowResult(HazardKind cause, float distance, int coins, bool isNewBest)
    {
        if (cause == HazardKind.Pitfall)
            causeText.text = "You fell!";
        else
            causeText.text = "You crashed!";

        distanceText.text = "Distance: " + distance.ToString("F0") + " m";
        coinsText.text = "Coins: " + coins;

        if (isNewBest)
            bestText.text = "NEW BEST!";
        else
            bestText.text = "Best: " + PlayerProfile.BestDistance.ToString("F0") + " m";
    }

    public void Restart()
    {
        gameManager.Restart();
    }

    public void GoToMainMenu()
    {
        gameManager.GoToMainMenu();
    }

    public void PlayClickSound()
    {
        GameAudio.Instance.PlayClick();
    }
}
