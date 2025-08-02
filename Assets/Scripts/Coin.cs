using UnityEngine;
using UnityEngine.SceneManagement;

public class Coin : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Player collects the coin
            gameObject.SetActive(false);
            ScoreManager.instance.AddScore(10);

            // Notify remote player to collect the same coin
            RemoteEventManager.Instance.SyncCoinCollection();
        }
    }
}
