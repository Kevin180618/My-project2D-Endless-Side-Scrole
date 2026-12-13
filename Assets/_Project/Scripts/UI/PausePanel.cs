using UnityEngine;

public class PausePanel : MonoBehaviour
{
    [HideInInspector] public GameManager gameManager;

    public void Resume()
    {
        gameManager.Resume();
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
