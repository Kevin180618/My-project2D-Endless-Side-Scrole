using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class RunHud : MonoBehaviour
{
    public CoinWallet wallet;
    public PlayerPowers powers;
    public PlayerRunner runner;
    public Text distanceText;

    [Header("Coins")]
    public CoinCounter coinCounter;
    public CoinFlyEffect coinFly;
    public Camera worldCamera;

    [Header("Power button")]
    public Image powerButtonImage;
    public Text powerButtonLabel;
    public Color shieldColor = new Color(0.3f, 0.75f, 1f);
    public Color emptyColor = new Color(1f, 1f, 1f, 0.35f);

    [Header("Power count")]
    public RectTransform powerBadge;
    public Text powerBadgeText;

    [Header("Power cooldown")]
    public Image cooldownOverlay;
    public Text cooldownText;

    private int shownShields;

    void Start()
    {
        coinCounter.Show(0);
        ShowShieldCount(powers.ownedShields);
    }

    void Update()
    {
        distanceText.text = runner.distance.ToString("F0") + " m";

        UpdateShieldCount();
        UpdateCooldown();
    }

    public void ShowCoinCollected(Vector3 coinPosition)
    {
        Vector3 screenPosition = worldCamera.WorldToScreenPoint(coinPosition);
        screenPosition.z = 0f;
        coinFly.PlaySingle(screenPosition, wallet.runCoins);
    }

    void UpdateShieldCount()
    {
        int shields = powers.ownedShields;
        if (shields == shownShields)
            return;

        bool gotNewShield = shields > shownShields;
        ShowShieldCount(shields);

        powerBadge.DOKill(true);
        if (gotNewShield)
            powerBadge.DOPunchScale(Vector3.one * 0.4f, 0.3f, 6, 0.5f).SetLink(powerBadge.gameObject);
    }

    void ShowShieldCount(int shields)
    {
        shownShields = shields;
        powerBadge.gameObject.SetActive(shields > 0);
        powerBadgeText.text = shields.ToString();
        powerButtonImage.color = shields > 0 ? shieldColor : emptyColor;
    }

    void UpdateCooldown()
    {
        bool onCooldown = powers.shieldTimer > 0f;
        cooldownOverlay.enabled = onCooldown;
        cooldownText.enabled = onCooldown;
        powerButtonLabel.enabled = !onCooldown;

        if (!onCooldown)
            return;

        float timeLeft = powers.shieldTimer;
        cooldownOverlay.fillAmount = timeLeft / powers.settings.shieldDuration;

        if (timeLeft >= 1f)
            cooldownText.text = Mathf.CeilToInt(timeLeft) + "s";
        else
            cooldownText.text = timeLeft.ToString("0.0") + "s";
    }
}
