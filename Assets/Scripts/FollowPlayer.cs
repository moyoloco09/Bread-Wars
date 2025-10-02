using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public Transform player; // Reference to the player
    public Vector3 offset;   // Camera offset

    // Update is called once per frame
    void Update()
    {
        transform.position = player.position + offset; // Applies offset to camera
    }
}
