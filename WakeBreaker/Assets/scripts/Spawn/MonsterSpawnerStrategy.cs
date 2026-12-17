using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.U2D.Animation;

public class MonsterSpawnerStrategy : ISpawnStrategy
{
    private MonsterDataSo _monsterDataSo;

    public MonsterSpawnerStrategy(MonsterDataSo monsterDataSo)
    {
        _monsterDataSo = monsterDataSo;
    }
    
    private GameObject OnCreate()
    {
        if (_monsterDataSo == null || _monsterDataSo.Prefab == null)   
            return null;
        //prefab을 동적으로 하이러라키에 생성해주는 코드    
        var enemy = Object.Instantiate(_monsterDataSo.Prefab);
        return enemy;
    }

    public void Update()
    {
        
    }


    public GameObject SpawnObject()
    {
        var monster = PoolingManager.Instance.Get(_monsterDataSo.Prefab);
        // 데이터 초기화
        var monsterDataInitializers = monster.GetComponents<IMonsterDataInitializer>();
        foreach (var initializer in monsterDataInitializers)
        {
            initializer.Initialize(_monsterDataSo);
        }
        
        var library = monster.GetComponent<SpriteLibrary>();
        library.spriteLibraryAsset = _monsterDataSo.SpriteLibraryAsset;
        return monster;
        
    }

    public void Release(GameObject monster)
    {
        PoolingManager.Instance.Release(monster);
    }
}