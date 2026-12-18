using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;


public class PoolingManager : Managers<PoolingManager>
{
    // 실질적인 Object Pool을 담당할 Dictionary
    private Dictionary<GameObject, ObjectPool<GameObject>> _pools = new ();
    
    // 꺼내간 인스턴스를 반환할 때 돌아갈 Object Pool을 관리하는 Dictionary
    private Dictionary<GameObject, ObjectPool<GameObject>> _owners = new();

    // 넘겨받은 prefeb을 기준으로 Object Pool을 생성해주는 메서드
    public ObjectPool<GameObject> CreatePool(GameObject prefeb)
    {
        
        if (!_pools.TryGetValue(prefeb, out var pool))
        {
            pool = new ObjectPool<GameObject>( 
                () => Instantiate(prefeb), 
                go => go.SetActive(true),
                go => go.SetActive(false));
            _pools.Add(prefeb, pool);
            
        }
        return pool;
    }
    
    //prefeb을 넘기면 해당 GameObject가 반환되는 메서드
    public GameObject Get(GameObject prefeb, Vector3 position, Quaternion rotation)
    {
        var pool = CreatePool(prefeb);
        var instance = pool.Get();
        instance.transform.position = position;
        instance.transform.rotation = rotation;
        // 생성된 객체가 반환할 pool을 등록한다
        _owners.Add(instance, pool);
        return instance;
    }

    public GameObject Get(GameObject prefeb)
    {
        return Get(prefeb, Vector3.zero, Quaternion.identity);
    }
    
    //특정 Component를 가져오는 메서드
    public T Get<T>(GameObject prefeb, Vector3 position, Quaternion rotation) where T : Component
    {
        var instanced = Get(prefeb, position, rotation);
        return instanced.GetComponent<T>();
    }

    // 오브젝트를 반환하는 메서드
    public void Release(GameObject instance)
    {
        if (_owners.TryGetValue(instance, out var pool))
        {
            pool.Release(instance);
            _owners.Remove(instance);
        }
        else
        {
            Destroy(instance);
        }
    }

    public void Release(Component instance)
    {
        Release(instance.gameObject);
    }
}

