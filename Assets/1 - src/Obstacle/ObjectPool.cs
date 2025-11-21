using System.Collections.Generic;
using UnityEngine;

public class ObjectPool
{
    private GameObject[] prefabs;
    private Transform parent;
    private Queue<GameObject> pool = new Queue<GameObject>();

    public ObjectPool(GameObject[] prefabs, int initialSize, Transform parent = null)
    {
        this.prefabs = prefabs;
        this.parent = parent;

        for (int i = 0; i < initialSize; i++)
        {
            GameObject obj = CreateRandomPrefab();
            obj.SetActive(false);
            pool.Enqueue(obj);
        }
    }

    private GameObject CreateRandomPrefab()
    {
        int index = Random.Range(0, prefabs.Length);
        return Object.Instantiate(prefabs[index], parent);
    }

    public GameObject Get()
    {
        if (pool.Count > 0)
        {
            GameObject obj = pool.Dequeue();
            obj.SetActive(true);
            return obj;
        }

        return CreateRandomPrefab();
    }

    public void Return(GameObject obj)
    {
        obj.GetComponent<Obstacle>()?.ResetMaterial();
        obj.GetComponent<MeshRenderer>().enabled = true;
        obj.transform.Find("Border").gameObject.SetActive(true);
        obj.SetActive(false);
        pool.Enqueue(obj);
    }
}
