using Solo.MOST_IN_ONE;
using UnityEngine;

public class GameHaptics : MonoBehaviour
{
    public MOST_HapticFeedback.HapticTypes coinHaptic = MOST_HapticFeedback.HapticTypes.LightImpact;
    public float coinCooldown = 0.08f;
    public MOST_HapticFeedback.HapticTypes obstacleHitHaptic = MOST_HapticFeedback.HapticTypes.HeavyImpact;
    public MOST_HapticFeedback.HapticTypes pitfallHaptic = MOST_HapticFeedback.HapticTypes.Failure;

    void Start()
    {
        MOST_HapticFeedback.Prewarm();
    }

    public void PlayCoinHaptic()
    {
        MOST_HapticFeedback.GenerateWithCooldown(coinHaptic, coinCooldown);
    }

    public void PlayDeathHaptic(HazardKind cause)
    {
        if (cause == HazardKind.Pitfall)
            MOST_HapticFeedback.Generate(pitfallHaptic);
        else
            MOST_HapticFeedback.Generate(obstacleHitHaptic);
    }
}
