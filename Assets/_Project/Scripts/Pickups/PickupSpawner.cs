using System.Collections.Generic;
using UnityEngine;

public class PickupSpawner : MonoBehaviour
{
    public PickupSpawnSettings settings;
    public Transform target;

    private List<Pickup> activePickups = new List<Pickup>();
    private ObjectPool coinPool;
    private ObjectPool shieldPool;
    private float startX;
    private float lastShieldX = -1000f;

    void Awake()
    {
        startX = target.position.x;
        coinPool = new ObjectPool(settings.coinPrefab.gameObject, transform, 40);
        shieldPool = new ObjectPool(settings.shieldPrefab.gameObject, transform, 2);
    }

    void Update()
    {
        float removeX = target.position.x - settings.despawnBehindDistance;

        for (int i = activePickups.Count - 1; i >= 0; i--)
        {
            if (activePickups[i].transform.position.x < removeX)
                RemovePickup(activePickups[i]);
        }
    }

    public void FillChunk(LevelChunk chunk)
    {
        Physics2D.SyncTransforms();

        if (TrySpawnShield(chunk))
            return;

        if (Random.value < settings.coinRowChance)
            SpawnCoinRow(chunk);
    }

    bool TrySpawnShield(LevelChunk chunk)
    {
        float middleX = chunk.transform.position.x + chunk.width / 2f;

        if (middleX - startX < settings.powerUnlockDistance)
            return false;
        if (middleX - lastShieldX < settings.minDistanceBetweenPowers)
            return false;
        if (Random.value >= settings.powerChancePerChunk)
            return false;

        float groundY = chunk.transform.position.y;
        for (float offset = 0f; offset < chunk.width / 2f; offset++)
        {
            if (TryPlaceShield(middleX + offset, groundY) || TryPlaceShield(middleX - offset, groundY))
                return true;
        }

        return false;
    }

    bool TryPlaceShield(float x, float groundY)
    {
        Vector2 position = new Vector2(x, groundY + settings.powerHeight);
        if (!IsFree(position) || !HasGroundBelow(position, groundY))
            return false;

        SpawnPickup(shieldPool, position);
        lastShieldX = x;
        return true;
    }

    void SpawnCoinRow(LevelChunk chunk)
    {
        int maxCoins = Mathf.Max(1, Mathf.FloorToInt((chunk.width - 1f) / settings.coinSpacing));
        int coinCount = Random.Range(settings.minCoinsPerRow, settings.maxCoinsPerRow + 1);
        coinCount = Mathf.Min(coinCount, maxCoins);

        float rowWidth = (coinCount - 1) * settings.coinSpacing;
        float firstCoinX = chunk.transform.position.x + (chunk.width - rowWidth) / 2f;

        for (int i = 0; i < coinCount; i++)
            SpawnCoin(firstCoinX + i * settings.coinSpacing, chunk.transform.position.y);
    }

    void SpawnCoin(float x, float groundY)
    {
        bool hasGround = HasGroundBelow(new Vector2(x, groundY + 0.5f), groundY);

        foreach (float height in settings.coinHeights)
        {
            if (!hasGround && height < 2f)
                continue;

            Vector2 position = new Vector2(x, groundY + height);
            if (IsFree(position))
            {
                SpawnPickup(coinPool, position);
                return;
            }
        }
    }

    bool IsFree(Vector2 position)
    {
        foreach (Collider2D other in Physics2D.OverlapCircleAll(position, settings.clearanceRadius))
        {
            if (other.GetComponent<Pickup>() == null)
                return false;
        }

        return true;
    }

    bool HasGroundBelow(Vector2 position, float groundY)
    {
        float rayLength = position.y - groundY + 1.5f;

        foreach (RaycastHit2D hit in Physics2D.RaycastAll(position, Vector2.down, rayLength))
        {
            if (!hit.collider.isTrigger && hit.collider.GetComponentInParent<Hazard>() == null)
                return true;
        }

        return false;
    }

    void SpawnPickup(ObjectPool pool, Vector2 position)
    {
        Pickup pickup = pool.Get().GetComponent<Pickup>();
        pickup.spawner = this;
        pickup.PlaceAt(position);
        activePickups.Add(pickup);
    }

    public void RemovePickup(Pickup pickup)
    {
        activePickups.Remove(pickup);

        if (pickup.kind == PickupKind.Coin)
            coinPool.Return(pickup.gameObject);
        else
            shieldPool.Return(pickup.gameObject);
    }
}
