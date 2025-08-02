using UnityEngine;
using UnityEngine.UIElements;

public class RemotePlayerController : MonoBehaviour
{
    public Transform realPlayer;
    private Vector3 targetPosition;
    private float lerpSpeed = 10f;

    // Define correct mirrored lanes for remote player
    private float[] lanePositions = { -3.5f, -2f, -0.5f }; // Left, Middle, Right

    void Start()
    {
        if (realPlayer != null)
        {
            transform.position = new Vector3(-3, realPlayer.position.y, realPlayer.position.z);
            targetPosition = transform.position;
        }
    }

    void Update()
    {
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * lerpSpeed);
    }

    public void UpdateRemotePosition(Vector3 newPosition)
    {
        // Detect which lane the real player is in (0 = middle, -1 = left, 1 = right)
        int laneIndex = Mathf.RoundToInt((newPosition.x - 1.5f) / 1.5f);
        laneIndex = Mathf.Clamp(laneIndex, -1, 1);

        int mirroredLaneIndex = laneIndex + 1; // Shift index to match array positions (0,1,2)
        if (mirroredLaneIndex < 0 || mirroredLaneIndex >= lanePositions.Length) return;

        float mirroredX = lanePositions[mirroredLaneIndex];

        targetPosition = new Vector3(mirroredX, newPosition.y, newPosition.z);
        Debug.Log($"[RECEIVED] Position: {targetPosition} | Data Size: {sizeof(float) * 3} bytes");
    }

    public void CollectCoin()
    {
        // Trigger coin collection effect
        Debug.Log("Remote player collected coin.");
    }

    public void Crash()
    {
        Debug.Log("Remote player crashed.");
    }
}
