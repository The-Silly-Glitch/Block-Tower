using System.Collections;
using UnityEngine;

public class BlockController : MonoBehaviour
{
    private static bool firstBlockHasLanded = false;

    [Header("Game Feel Settings")]
    public float settleTime = 2f;
    public float stableVelocityThreshold = 0.1f;

    // References
    private Rigidbody2D rb;
    private SpawnerController spawnerController;
    private CameraController cameraController;

    // State
    private bool isDropped = false;
    private bool hasLanded = false;

    public static void ResetFirstBlockFlag()
    {
        firstBlockHasLanded = false;
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spawnerController = FindObjectOfType<SpawnerController>();
        cameraController = FindObjectOfType<CameraController>();
    }

    void Update()
    {
        // --- Game Over Check ---
        if (isDropped)
        {
            // Ask the GameManager for the top of the tower, not the spawner
            if (transform.position.y < GameManager.Instance.GetTopBlockY())
            {
                // Tell the GameManager to end the game
                GameManager.Instance.GameOver();
                this.enabled = false;
            }
        }

        // --- Player Input ---
        if (!isDropped)
        {
            if (Input.GetMouseButtonDown(0))
            {
                DropBlock();
            }
        }
    }

    void DropBlock()
    {
        isDropped = true;
        transform.SetParent(null);
        rb.gravityScale = 2f;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDropped && !hasLanded)
        {
            if (collision.gameObject.CompareTag("Floor") || collision.gameObject.CompareTag("Block"))
            {
                // Game over if a non-first block hits the floor
                if (collision.gameObject.CompareTag("Floor") && firstBlockHasLanded)
                {
                    GameManager.Instance.GameOver();
                    this.enabled = false;
                    return;
                }

                hasLanded = true;

                if (collision.gameObject.CompareTag("Floor"))
                {
                    firstBlockHasLanded = true;
                }

                // Visuals happen immediately
                spawnerController.RaiseSpawnPoint();
                spawnerController.SpawnNewBlock();
                cameraController.MoveUp();

                // Check for stability
                StartCoroutine(SettleAndCheck());
            }
        }
    }

    private IEnumerator SettleAndCheck()
    {
        yield return new WaitForSeconds(settleTime);

        if (rb.velocity.magnitude < stableVelocityThreshold)
        {
            // --- SUCCESS ---
            rb.bodyType = RigidbodyType2D.Static;

            // Report the successful landing to the GameManager
            // The GameManager will handle score and tracking the tower height.
            GameManager.Instance.BlockLandedSuccessfully(this.transform);

            // Disable this script, its job is done.
            this.enabled = false;
        }
        
    }
}