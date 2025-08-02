using UnityEngine;

public class RemoteEventManager : MonoBehaviour
{
    public static RemoteEventManager Instance;
    public RemotePlayerController remotePlayer;
    public Vector3 lastSentPosition;
    private int receivedDataSize;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    public void SyncCoinCollection()
    {
        remotePlayer.CollectCoin();
    }

    public void SyncCrash()
    {
        remotePlayer.Crash();
    }

    public void CompareDataSizes(Vector3 rawPosition, Vector3 optimizedPosition)
    {
        int rawSize = sizeof(float) * 3;  // X, Y, Z = 3 floats
        int optimizedSize = sizeof(short) * 3;  // Quantized X, Y, Z = 3 shorts

        float reductionPercentage = 100f * (1f - ((float)optimizedSize / rawSize));

        Debug.Log($"[DATA SIZE] Raw: {rawSize} bytes | Optimized: {optimizedSize} bytes | Reduction: {reductionPercentage:F2}%");
    }
}
