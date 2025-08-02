using UnityEngine;
using System.Collections.Generic;

public class GroundSpawner : MonoBehaviour
{
    public GameObject groundPrefab;
    public int poolSize = 5;
    public float groundLength = 10f;

    private Queue<GameObject> groundPool = new Queue<GameObject>();
    private Transform player;
    private Transform poolParent;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        poolParent = new GameObject(groundPrefab.name + "_Pool").transform;
        for (int i = 0; i < poolSize; i++)
        {
            GameObject ground = Instantiate(groundPrefab, new Vector3(2, 0, i * groundLength), Quaternion.identity);
            ground.transform.SetParent(poolParent);
            groundPool.Enqueue(ground);
        }
    }

    void Update()
    {
        if (player.position.z > groundPool.Peek().transform.position.z + groundLength)
        {
            ReuseGround();
        }
    }

    void ReuseGround()
    {
        GameObject oldGround = groundPool.Dequeue();
        oldGround.transform.position += Vector3.forward * groundLength * poolSize;
        groundPool.Enqueue(oldGround);
    }
}
