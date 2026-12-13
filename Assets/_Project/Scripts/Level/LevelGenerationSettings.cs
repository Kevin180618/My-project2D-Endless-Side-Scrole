using UnityEngine;

[CreateAssetMenu(menuName = "Endless Runner/Level Generation Settings")]
public class LevelGenerationSettings : ScriptableObject
{
    [System.Serializable]
    public class ChunkOption
    {
        public LevelChunk prefab;
        public float weight;
        public float unlockDistance;
    }

    [Header("Chunks")]
    public LevelChunk startChunk;
    public ChunkOption[] chunkOptions;
    public float safeStartDistance = 20f;

    [Header("Spawning")]
    public float spawnAheadDistance = 35f;
    public float despawnBehindDistance = 20f;
    public float groundY;
}
