using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [Header("Tracked Object")]
    public Transform objectToTrack;

    [Header("Level Prefabs")]
    public GameObject[] levelPrefabs;

    [Header("Generator Settings")]
    public float spawnInterval = 3f;

    private float nextSpawnY;

    void Start()
    {
        if (objectToTrack == null)
        {
            
            this.enabled = false;
            return;
        }

        if (levelPrefabs.Length == 0)
        {
            
            this.enabled = false;
            return;
        }

        nextSpawnY = objectToTrack.position.y + spawnInterval;
    }

    void Update()
    {
        if (objectToTrack.position.y >= nextSpawnY)
        {
            SpawnLevelPiece();
        }
    }

    void SpawnLevelPiece()
    {
        int randomIndex = Random.Range(0, levelPrefabs.Length);
        GameObject prefabToSpawn = levelPrefabs[randomIndex];

        // --- THIS LINE IS CHANGED ---
        // Instead of using the tracked object's X, we use a fixed value of -8.
        Vector3 spawnPosition = new Vector3(-8f, nextSpawnY, 0);

        Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);
        

        nextSpawnY += spawnInterval;
    }
}