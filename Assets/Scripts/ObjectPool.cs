using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 对象池管理器
/// 用于复用GameObject，减少Instantiate/Destroy开销
/// </summary>
public class ObjectPool : MonoBehaviour
{
    public GameObject prefab;
    public int initialSize = 10;

    private Queue<GameObject> pool = new Queue<GameObject>();

    void Start()
    {
        // 预热对象池
        for (int i = 0; i < initialSize; i++)
        {
            GameObject obj = CreateNewObject();
            obj.SetActive(false);
            pool.Enqueue(obj);
        }
    }

    public GameObject Get()
    {
        GameObject obj;
        if (pool.Count > 0)
        {
            obj = pool.Dequeue();
        }
        else
        {
            obj = CreateNewObject();
        }
        obj.SetActive(true);
        return obj;
    }

    public void Return(GameObject obj)
    {
        obj.SetActive(false);
        pool.Enqueue(obj);
    }

    private GameObject CreateNewObject()
    {
        GameObject obj = Instantiate(prefab);
        obj.transform.SetParent(transform);
        return obj;
    }
}

// 使用示例
public class Bullet : MonoBehaviour
{
    public ObjectPool pool;

    void Start()
    {
        // 2秒后自动回收
        Invoke("ReturnToPool", 2f);
    }

    void ReturnToPool()
    {
        pool.Return(gameObject);
    }
}
