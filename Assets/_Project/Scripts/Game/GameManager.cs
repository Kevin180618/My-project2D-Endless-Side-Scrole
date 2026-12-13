using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public PlayerRunner playerRunner;
    public PlayerPowers powers;
    public PlayerActionInput actionInput;
    public CoinWallet coinWallet;
    public GameplayMenus menus;
    public GameHaptics haptics;
    public string mainMenuSceneName = "Dashboard";

    private bool isPaused;
    private bool isGameOver;
    private float savedDistance;

    void Awake()
    {
        Time.timeScale = 1f;
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        if (keyboard.escapeKey.wasPressedThisFrame || keyboard.pKey.wasPressedThisFrame)
        {
            if (isPaused)
                Resume();
            else
                Pause();
        }
    }

    public void Pause()
    {
        if (isGameOver)
            return;

        isPaused = true;
        Time.timeScale = 0f;
        actionInput.inputEnabled = false;
        menus.ShowPause(true);
    }

    public void Resume()
    {
        isPaused = false;
        Time.timeScale = 1f;
        actionInput.inputEnabled = true;
        menus.ShowPause(false);
    }

    public void EndRun(HazardKind cause)
    {
        isGameOver = true;
        playerRunner.StopRun();
        powers.EndShield();
        actionInput.inputEnabled = false;
        haptics.PlayDeathHaptic(cause);

        bool isNewBest = playerRunner.distance > PlayerProfile.BestDistance;
        SaveProgress();

        menus.ShowGameOver(cause, playerRunner.distance, coinWallet.runCoins, isNewBest);
    }

    public void Restart()
    {
        SaveProgress();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        SaveProgress();
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void PlayClickSound()
    {
        GameAudio.Instance.PlayClick();
    }

    void SaveProgress()
    {
        coinWallet.SaveCoins();

        float distance = playerRunner.distance;
        PlayerProfile.RecordRunDistance(distance - savedDistance, distance);
        savedDistance = distance;
    }

    void OnApplicationQuit()
    {
        SaveProgress();
    }

#if !UNITY_EDITOR
    void OnApplicationPause(bool paused)
    {
        if (paused)
        {
            Pause();
            SaveProgress();
        }
    }
#endif
}
