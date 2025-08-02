using UnityEngine;

public class Obstacle : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Player crashes, trigger game over
            GameManager.instance.GameOver();

            // Notify remote player about crash
            RemoteEventManager.Instance.SyncCrash();
        }
    }
}
