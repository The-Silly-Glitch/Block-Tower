using UnityEngine;

public class AutoMoveLeftToRight : MonoBehaviour
{
    // The speed at which the object will move.
    // 'public' makes this variable visible and editable in the Unity Inspector.
    public float speed = 5f;

    // Update is called once per frame
    void Update()
    {
        // Move the object to the right based on the speed.
        // Vector3.right is a shortcut for new Vector3(1, 0, 0).
        // Time.deltaTime makes the movement smooth and independent of the frame rate.
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }
}