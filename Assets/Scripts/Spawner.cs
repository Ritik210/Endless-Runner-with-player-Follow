using System.Linq;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public ObjectPool obstaclePool;
    public ObjectPool coinPool;
    public ObjectPool remoteObstaclePool;
    public ObjectPool remoteCoinPool;

    private float spawnRate = 1.2f;
    private float timer;

    // Lanes for the right side (player) and their mirrored left-side lanes (remote player)
    private float[] rightLanes = { 0.5f, 2f, 3.5f };
    private float[] leftLanes = { -3.5f, -2f, -0.5f };

    public Transform player;
    public float spawnDistance = 20f;


    void Update()
    {
        // Dynamically decrease spawn rate for increasing difficulty
        spawnRate = Mathf.Max(0.8f, 1.5f - Time.timeSinceLevelLoad * 0.001f);

        timer += Time.deltaTime;
        if (timer >= spawnRate)
        {
            timer = 0;
            SpawnObjects();
        }
    }

    void SpawnObjects()
    {
        if (player == null) return;

        // Shuffle lanes to randomize spawning
        int[] laneIndexes = Enumerable.Range(0, rightLanes.Length).OrderBy(x => Random.value).ToArray();

        bool obstacleSpawned = false; // Ensures only one obstacle per spawn cycle

        foreach (int laneIndex in laneIndexes)
        {
            float rightLaneX = rightLanes[laneIndex];
            float leftLaneX = leftLanes[laneIndex];
            Vector3 spawnPos = new Vector3(rightLaneX, 0.5f, player.position.z + spawnDistance);
            Vector3 mirroredPos = new Vector3(leftLaneX, 0.5f, spawnPos.z);

            if (!obstacleSpawned && Random.value < 0.6f)
            {
                obstaclePool.GetPooledObject(spawnPos);
                remoteObstaclePool.GetPooledObject(mirroredPos);
                obstacleSpawned = true;
            }
            else if (Random.value < 0.5f)
            {
                Vector3 coinSpawnPos = new Vector3(rightLaneX, 1f, player.position.z + spawnDistance);
                Vector3 remoteCoinSpawnPos = new Vector3(leftLaneX, 1f, spawnPos.z);

                coinPool.GetPooledObject(coinSpawnPos);
                remoteCoinPool.GetPooledObject(remoteCoinSpawnPos);
            }
        }
    }
}