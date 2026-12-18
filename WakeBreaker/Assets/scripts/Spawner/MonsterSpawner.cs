using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.U2D.Animation;

public class MonsterSpawner
{
    private MonsterDataSo _monsterDataSo;
    private StageLevelData _stageLevelData;
    private float _timer;

    public MonsterSpawner(StageLevelData stageLevelData,MonsterDataSo monsterDataSo)
    {
        _stageLevelData = stageLevelData;
        _monsterDataSo = monsterDataSo;
        _timer = 0;
    }
    
    private GameObject OnCreate()
    {
        if (_monsterDataSo == null || _monsterDataSo.Prefab == null)   
            return null;
        //prefab을 동적으로 하이러라키에 생성해주는 코드    
        var enemy = Object.Instantiate(_monsterDataSo.Prefab);
        return enemy;
    }

    public void Update(float stageInterval ,Vector3 SpawnPosition)
    {
        if (stageInterval < _stageLevelData.StartTime ||
            stageInterval > _stageLevelData.EndTime)
            return;
        if (_monsterDataSo.SpawnInterval <= 0) 
            return;
        
        _timer += Time.deltaTime;
        if (_timer < _monsterDataSo.SpawnInterval)
            return;

        _timer = 0;
        var monster = SpawnObject();
        monster.transform.position = SpawnPosition;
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