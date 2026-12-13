using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public string gameSceneName = "Play";

    [Header("Panel prefabs")]
    public ShopPanel shopPanelPrefab;
    public LeaderboardPanel leaderboardPanelPrefab;
    public SettingsPanel settingsPanelPrefab;
    public Transform panelParent;
    public Image panelBackground;

    [Header("Given to the shop panel")]
    public CoinCounter coinCounter;
    public CoinFlyEffect coinFly;
    public PowerCounter powerCounter;

    private MenuPanel openPanel;

    void Start()
    {
        coinCounter.Show(PlayerProfile.Coins);
        panelBackground.enabled = false;
    }

    public void StartGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void OpenShop()
    {
        ShopPanel shop = Instantiate(shopPanelPrefab, panelParent);
        shop.coinCounter = coinCounter;
        shop.coinFly = coinFly;
        shop.powerCounter = powerCounter;
        SetOpenPanel(shop);
    }

    public void OpenLeaderboard()
    {
        SetOpenPanel(Instantiate(leaderboardPanelPrefab, panelParent));
    }

    public void OpenSettings()
    {
        SetOpenPanel(Instantiate(settingsPanelPrefab, panelParent));
    }

    public void BackToMain()
    {
        CloseOpenPanel();
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void PlayClickSound()
    {
        GameAudio.Instance.PlayClick();
    }

    void SetOpenPanel(MenuPanel panel)
    {
        CloseOpenPanel();

        openPanel = panel;
        openPanel.mainMenu = this;
        panelBackground.enabled = true;
    }

    void CloseOpenPanel()
    {
        if (openPanel != null)
            Destroy(openPanel.gameObject);

        openPanel = null;
        panelBackground.enabled = false;
    }
}
