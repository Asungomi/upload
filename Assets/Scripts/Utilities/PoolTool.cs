using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;


[DefaultExecutionOrder(order:-100)]
public class PoolTool : MonoBehaviour
{
    public GameObject objPrefab;
    private ObjectPool<GameObject> pool;
    private void Awake()
    {
        //初始化对象池
        pool = new ObjectPool<GameObject>(
            createFunc: () => Instantiate(objPrefab, transform),
            actionOnGet: (obj) => obj.SetActive(value: true),
            actionOnRelease: (obj) => obj.SetActive(value: false),
            actionOnDestroy: (obj) => Destroy(obj),
            collectionCheck: false,
            defaultCapacity: 10,
            maxSize: 20
        );

        PreFillPool(count: 7);
    }

    private void PreFillPool(int count)
    {
        var preFillArray = new GameObject[count];
        for(int i = 0; i < count; i++)
        {
            preFillArray[i] = pool.Get();
        }
        foreach (var item in preFillArray)
        {
            pool.Release(item);
        }
    }

    public void ReturnObjectToPool(GameObject obj)
    {
        pool.Release(obj);
    }
    public GameObject GetObjectFromPool()
    {
        return pool.Get();
    }
}
