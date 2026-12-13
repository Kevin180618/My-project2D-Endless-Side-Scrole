using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    public LevelGenerationSettings settings;
    public PickupSpawner pickupSpawner;
    public Transform target;

    private Queue<LevelChunk> activeChunks = new Queue<LevelChunk>();
    private ObjectPool startPool;
    private ObjectPool[] pools;
    private float startX;
    private float nextChunkX;

    void Start()
    {
        startPool = CreatePool(settings.startChunk);

        pools = new ObjectPool[settings.chunkOptions.Length];
        for (int i = 0; i < pools.Length; i++)
            pools[i] = CreatePool(settings.chunkOptions[i].prefab);

        startX = target.position.x;
        nextChunkX = startX - settings.despawnBehindDistance;
        SpawnChunksAhead();
    }

    void Update()
    {
        RemoveOldChunks();
        SpawnChunksAhead();
    }

    ObjectPool CreatePool(LevelChunk prefab)
    {
        float visibleLength = settings.spawnAheadDistance + settings.despawnBehindDistance;
        int count = Mathf.CeilToInt(visibleLength / prefab.width) + 2;
        return new ObjectPool(prefab.gameObject, transform, count);
    }

    void SpawnChunksAhead()
    {
        while (nextChunkX < target.position.x + settings.spawnAheadDistance)
            SpawnChunk();
    }

    void RemoveOldChunks()
    {
        float removeX = target.position.x - settings.despawnBehindDistance;

        while (activeChunks.Count > 0)
        {
            LevelChunk oldest = activeChunks.Peek();
            if (oldest.transform.position.x + oldest.width >= removeX)
                break;

            activeChunks.Dequeue();
            oldest.pool.Return(oldest.gameObject);
        }
    }

    void SpawnChunk()
    {
        float distance = nextChunkX - startX;
        bool isSafeStart = distance < settings.safeStartDistance;
        ObjectPool pool = isSafeStart ? startPool : PickRandomPool(distance);

        LevelChunk chunk = pool.Get().GetComponent<LevelChunk>();
        chunk.pool = pool;
        chunk.transform.position = new Vector3(nextChunkX, settings.groundY, 0f);

        activeChunks.Enqueue(chunk);
        nextChunkX += chunk.width;

        if (!isSafeStart)
            pickupSpawner.FillChunk(chunk);
    }

    ObjectPool PickRandomPool(float distance)
    {
        float totalWeight = 0f;
        foreach (LevelGenerationSettings.ChunkOption option in settings.chunkOptions)
        {
            if (distance >= option.unlockDistance)
                totalWeight += option.weight;
        }

        float randomWeight = Random.Range(0f, totalWeight);
        for (int i = 0; i < pools.Length; i++)
        {
            LevelGenerationSettings.ChunkOption option = settings.chunkOptions[i];
            if (distance < option.unlockDistance)
                continue;

            randomWeight -= option.weight;
            if (randomWeight < 0f)
                return pools[i];
        }

        return startPool;
    }
}
