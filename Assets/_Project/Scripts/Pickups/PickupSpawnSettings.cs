using UnityEngine;

[CreateAssetMenu(menuName = "Endless Runner/Pickup Spawn Settings")]
public class PickupSpawnSettings : ScriptableObject
{
    [Header("Prefabs")]
    public Pickup coinPrefab;
    public Pickup shieldPrefab;

    [Header("Coins")]
    [Range(0f, 1f)] public float coinRowChance = 0.75f;
    public float coinSpacing = 1.2f;
    public int minCoinsPerRow = 3;
    public int maxCoinsPerRow = 7;
    public float[] coinHeights = { 0.8f, 2.6f };
    public float clearanceRadius = 0.45f;

    [Header("Powers")]
    [Range(0f, 1f)] public float powerChancePerChunk = 0.1f;
    public float powerUnlockDistance = 60f;
    public float minDistanceBetweenPowers = 80f;
    public float powerHeight = 1.2f;

    [Header("Recycling")]
    public float despawnBehindDistance = 20f;
}
