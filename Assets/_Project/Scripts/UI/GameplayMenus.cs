using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GameplayMenus : MonoBehaviour
{
    public GameManager gameManager;

    [Header("HUD")]
    public Button pauseButton;

    [Header("Panel prefabs")]
    public PausePanel pausePanelPrefab;
    public GameOverPanel gameOverPanelPrefab;
    public float gameOverDelay = 0.6f;

    private PausePanel pausePanel;

    public void ShowPause(bool paused)
    {
        pauseButton.gameObject.SetActive(!paused);

        if (paused && pausePanel == null)
        {
            pausePanel = Instantiate(pausePanelPrefab, transform);
            pausePanel.gameManager = gameManager;
        }
        else if (!paused && pausePanel != null)
        {
            Destroy(pausePanel.gameObject);
            pausePanel = null;
        }
    }

    public void ShowGameOver(HazardKind cause, float distance, int coins, bool isNewBest)
    {
        pauseButton.gameObject.SetActive(false);
        StartCoroutine(CreateGameOverPanel(cause, distance, coins, isNewBest));
    }

    IEnumerator CreateGameOverPanel(HazardKind cause, float distance, int coins, bool isNewBest)
    {
        yield return new WaitForSeconds(gameOverDelay);

        GameOverPanel panel = Instantiate(gameOverPanelPrefab, transform);
        panel.gameManager = gameManager;
        panel.ShowResult(cause, distance, coins, isNewBest);
    }
}
