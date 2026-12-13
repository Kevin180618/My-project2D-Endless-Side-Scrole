using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class ShopPanel : MenuPanel
{
    [Serializable]
    public class CoinPack
    {
        public int coins = 500;
        public string price = "$0.99";
        public int flyingCoins = 12;
        public Text coinsText;
        public Text priceText;
        public Button buyButton;
    }

    [HideInInspector] public CoinCounter coinCounter;
    [HideInInspector] public CoinFlyEffect coinFly;
    [HideInInspector] public PowerCounter powerCounter;

    [Header("Sections")]
    public GameObject powersSection;
    public GameObject coinsSection;
    public Button powersTab;
    public Button coinsTab;
    public Color selectedTabColor = new Color(1f, 0.64f, 0.2f);
    public Color idleTabColor = new Color(0.3f, 0.36f, 0.5f);

    [Header("Shield")]
    public int shieldPrice = 100;
    public Button shieldBuyButton;
    public Text shieldPriceText;
    public Text shieldOwnedText;

    [Header("Coin packs")]
    public CoinPack[] coinPacks;

    void Awake()
    {
        shieldPriceText.text = shieldPrice.ToString();

        foreach (CoinPack pack in coinPacks)
        {
            pack.coinsText.text = pack.coins.ToString("N0");
            pack.priceText.text = pack.price;
        }
    }

    void OnEnable()
    {
        ShowPowers();
        UpdateOwnedText();
    }

    public void ShowPowers()
    {
        powersSection.SetActive(true);
        coinsSection.SetActive(false);
        powersTab.image.color = selectedTabColor;
        coinsTab.image.color = idleTabColor;
    }

    public void ShowCoins()
    {
        powersSection.SetActive(false);
        coinsSection.SetActive(true);
        powersTab.image.color = idleTabColor;
        coinsTab.image.color = selectedTabColor;
    }

    public void BuyShield()
    {
        Transform button = shieldBuyButton.transform;
        button.DOKill(true);

        if (!PlayerProfile.TryBuyShield(shieldPrice))
        {
            button.DOPunchPosition(Vector3.right * 14f, 0.35f, 12, 0.5f).SetUpdate(true).SetLink(button.gameObject);
            coinCounter.PunchIcon();
            return;
        }

        button.DOPunchScale(Vector3.one * 0.12f, 0.25f, 6, 0.5f).SetUpdate(true).SetLink(button.gameObject);
        coinCounter.CountTo(PlayerProfile.Coins, 0.4f);
        powerCounter.Refresh();
        powerCounter.PunchIcon();
        UpdateOwnedText();
    }

    public void BuyCoins(int packIndex)
    {
        CoinPack pack = coinPacks[packIndex];
        PlayerProfile.AddPurchasedCoins(pack.coins);
        coinFly.PlayBurst(pack.buyButton.transform.position, pack.flyingCoins, PlayerProfile.Coins);
    }

    void UpdateOwnedText()
    {
        shieldOwnedText.text = "Owned: " + PlayerProfile.OwnedShields;
    }
}
