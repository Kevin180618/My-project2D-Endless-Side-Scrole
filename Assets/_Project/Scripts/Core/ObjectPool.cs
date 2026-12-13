using System.Collections.Generic;
using UnityEngine;

public class ObjectPool
{
    private GameObject prefab;
    private Transform parent;
    private Stack<GameObject> freeObjects = new Stack<GameObject>();

    public ObjectPool(GameObject prefab, Transform parent, int startCount)
    {
        this.prefab = prefab;
        this.parent = parent;

        for (int i = 0; i < startCount; i++)
            Return(Object.Instantiate(prefab, parent));
    }

    public GameObject Get()
    {
        if (freeObjects.Count == 0)
            Return(Object.Instantiate(prefab, parent));

        GameObject item = freeObjects.Pop();
        item.SetActive(true);
        return item;
    }

    public void Return(GameObject item)
    {
        item.SetActive(false);
        freeObjects.Push(item);
    }
}
