using UnityEngine;

public class PlayerPowers : MonoBehaviour
{
    public PowerSettings settings;
    public PlayerHazardDetector hazardDetector;
    public SpriteRenderer shieldVisual;

    [HideInInspector] public int ownedShields;
    [HideInInspector] public float shieldTimer;

    void Awake()
    {
        ownedShields = PlayerProfile.OwnedShields;
        shieldVisual.enabled = false;
    }

    void Update()
    {
        if (shieldTimer <= 0f)
            return;

        shieldTimer -= Time.deltaTime;

        if (shieldTimer <= 0f)
            EndShield();
        else if (shieldTimer < 1.5f)
            shieldVisual.enabled = Mathf.Repeat(shieldTimer * 8f, 1f) > 0.5f;
    }

    public void CollectShield()
    {
        PlayerProfile.AddShield();
        ownedShields = PlayerProfile.OwnedShields;
    }

    public void UseShield()
    {
        if (hazardDetector.isDead || shieldTimer > 0f)
            return;

        if (PlayerProfile.TryUseShield())
        {
            ownedShields = PlayerProfile.OwnedShields;
            StartShield();
        }
    }

    void StartShield()
    {
        shieldTimer = settings.shieldDuration;
        shieldVisual.enabled = true;
        hazardDetector.shieldOn = true;
    }

    public void EndShield()
    {
        shieldTimer = 0f;
        shieldVisual.enabled = false;
        hazardDetector.shieldOn = false;
        hazardDetector.RestoreIgnoredCollisions();
    }
}
