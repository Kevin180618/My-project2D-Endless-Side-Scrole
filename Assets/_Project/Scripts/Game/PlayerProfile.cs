using UnityEngine;

public static class PlayerProfile
{
    public static int Coins
    {
        get { return PlayerPrefs.GetInt("EarnedCoins", 0); }
        private set { PlayerPrefs.SetInt("EarnedCoins", value); }
    }

    public static int TotalEarnedCoins
    {
        get { return PlayerPrefs.GetInt("TotalEarnedCoins", 0); }
        private set { PlayerPrefs.SetInt("TotalEarnedCoins", value); }
    }

    public static int BestRunCoins
    {
        get { return PlayerPrefs.GetInt("BestRunCoins", 0); }
        private set { PlayerPrefs.SetInt("BestRunCoins", value); }
    }

    public static float TotalDistance
    {
        get { return PlayerPrefs.GetFloat("TotalDistance", 0f); }
        private set { PlayerPrefs.SetFloat("TotalDistance", value); }
    }

    public static float BestDistance
    {
        get { return PlayerPrefs.GetFloat("BestDistance", 0f); }
        private set { PlayerPrefs.SetFloat("BestDistance", value); }
    }

    public static int OwnedShields
    {
        get { return PlayerPrefs.GetInt("OwnedShields", 0); }
        private set { PlayerPrefs.SetInt("OwnedShields", value); }
    }

    public static void RecordRunCoins(int newCoins, int runCoins)
    {
        Coins += newCoins;
        TotalEarnedCoins += newCoins;
        BestRunCoins = Mathf.Max(BestRunCoins, runCoins);
        PlayerPrefs.Save();
    }

    public static void RecordRunDistance(float newDistance, float runDistance)
    {
        TotalDistance += newDistance;
        BestDistance = Mathf.Max(BestDistance, runDistance);
        PlayerPrefs.Save();
    }

    public static void AddPurchasedCoins(int amount)
    {
        Coins += amount;
        PlayerPrefs.Save();
    }

    public static bool TryBuyShield(int price)
    {
        if (Coins < price)
            return false;

        Coins -= price;
        AddShield();
        return true;
    }

    public static void AddShield()
    {
        OwnedShields++;
        PlayerPrefs.Save();
    }

    public static bool TryUseShield()
    {
        if (OwnedShields <= 0)
            return false;

        OwnedShields--;
        PlayerPrefs.Save();
        return true;
    }
}
