using UnityEngine;

public class PickupCollector : MonoBehaviour
{
    public CoinWallet wallet;
    public PlayerPowers powers;
    public PlayerHazardDetector hazardDetector;
    public RunHud hud;
    public GameHaptics haptics;

    public bool TryCollect(Pickup pickup)
    {
        if (hazardDetector.isDead)
            return false;

        if (pickup.kind == PickupKind.Coin)
        {
            wallet.Add(pickup.value);
            hud.ShowCoinCollected(pickup.transform.position);
            GameAudio.Instance.PlayCoin();
            haptics.PlayCoinHaptic();
        }
        else if (pickup.kind == PickupKind.Shield)
        {
            powers.CollectShield();
        }

        return true;
    }
}
