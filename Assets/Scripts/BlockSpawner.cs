using UnityEngine;

public class SpawnerController : MonoBehaviour
{
    // ... (all your existing variables are here) ...
    public GameObject blockPrefab;
    public Transform floor; 
    [Header("Movement Settings")]
    public float movementSpeed = 2.5f;
    public float movementDistance = 2.24f;
    public float raiseAmount = 1f;
    private Vector3 startPosition;
    private Transform lastPlacedBlock;


    void Start()
    {
        // --- ADD THIS LINE ---
        // Reset the flag to ensure a fresh start every time you play.
        BlockController.ResetFirstBlockFlag();

        startPosition = transform.position;
        if (floor != null)
        {
            lastPlacedBlock = floor;
        }
        SpawnNewBlock();
    }
    
    // ... (the rest of your SpawnerController script is unchanged) ...
    void Update()
    {
        float pingPongValue = Mathf.PingPong(Time.time * movementSpeed, movementDistance * 2);
        float xOffset = pingPongValue - movementDistance;
        transform.position = new Vector3(startPosition.x + xOffset, startPosition.y, startPosition.z);
    }
    public void SpawnNewBlock()
    {
        GameObject newBlock = Instantiate(blockPrefab, transform.position, transform.rotation);
        newBlock.transform.SetParent(this.transform);
    }
    public void RaiseSpawnPoint()
    {
        startPosition.y += raiseAmount;
    }
    public void SetNewTopBlock(Transform newBlock)
    {
        this.lastPlacedBlock = newBlock;
    }
    public float GetTopBlockY()
    {
        return lastPlacedBlock.position.y;
    }
}