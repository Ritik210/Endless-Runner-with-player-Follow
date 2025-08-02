using UnityEngine;
using System.Collections.Generic;

public class ObjectPool : MonoBehaviour
{
    public GameObject prefab;
    public int poolSize = 10;
    private Transform poolParent;
    private Queue<GameObject> pool = new Queue<GameObject>();

    void Start()
    {
        poolParent = new GameObject(prefab.name + "_Pool").transform;
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(prefab);
            obj.transform.SetParent(poolParent);
            obj.SetActive(false);
            pool.Enqueue(obj);
        }
    }

    public GameObject GetPooledObject(Vector3 position)
    {
        GameObject obj = pool.Dequeue();
        obj.SetActive(true);
        obj.transform.position = position;
        pool.Enqueue(obj);
        return obj;
    }
}
