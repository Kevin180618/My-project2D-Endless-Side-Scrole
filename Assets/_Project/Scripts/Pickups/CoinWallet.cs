using UnityEngine;

public class CoinWallet : MonoBehaviour
{
    [HideInInspector] public int runCoins;

    private int savedCoins;

    public void Add(int amount)
    {
        runCoins += amount;
    }

    public void SaveCoins()
    {
        PlayerProfile.RecordRunCoins(runCoins - savedCoins, runCoins);
        savedCoins = runCoins;
    }
}
