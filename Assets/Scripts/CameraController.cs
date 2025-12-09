using UnityEngine;

public class CameraController : MonoBehaviour
{
    // The target position the camera will move towards.
    private Vector3 targetPosition;

    // How quickly the camera follows the target position. Higher values are faster.
    public float smoothSpeed = 5f;

    // The fixed height the camera will move up each time.
    public float blockHeight = 2.3064f;

    void Start()
    {
        // Initialize the target position to the camera's starting position.
        targetPosition = transform.position;
    }

    // Using LateUpdate ensures all game logic (like block placement) is finished
    // before we move the camera in that same frame.
    void LateUpdate()
    {
        // Smoothly interpolate from the camera's current position to the target position.
        // Vector3.Lerp is great for creating this kind of smooth "catching up" motion.
        transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);
    }

    /// <summary>
    /// This public method updates the target position for the camera to move up.
    /// Other scripts can call this function.
    /// </summary>
    public void MoveUp()
    {
        targetPosition += new Vector3(0, blockHeight, 0);
    }
}