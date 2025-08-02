using UnityEngine;

public class Camera : MonoBehaviour
{
    
    public Transform player; 
    public Transform remotePlayer;
    public float smoothSpeed = 5f;
    private Vector3 offset;

    void Start()
    {
        offset = new Vector3(0, 7, -10); // Default offset
    }

    void LateUpdate()
    {
        if (player == null || remotePlayer == null) return;

        // Calculate center position between both players
        float centerX = (player.position.x + remotePlayer.position.x) / 2f;
        Vector3 desiredPosition = new Vector3(centerX, player.position.y + offset.y, player.position.z + offset.z);

        // Smoothly move the camera
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
    }
}
