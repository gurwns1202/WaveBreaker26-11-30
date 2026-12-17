using System;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Pool;
using Random = UnityEngine.Random;
using System.Collections.Generic;

public class SpawnManager : Managers<SpawnManager>
{
    public enum SpawnType
    {
        Monster,
        RewardItem
    }
 
    // 몬스터 Prefab
    [SerializeField]private StageDataSo stageDataSo;
    
    //Reward Data
    [SerializeField] private RewardDataSo _rewardDataSo;

    // Player 오브젝트
    [SerializeField] private GameObject _player;

    // 플레이어를 중심으로 몬스터를 스폰할 거리 최소 Radius
    [SerializeField] private float _spawnMinRadius;

    //플레이어를 중심으로 몬스터를 스폰한 최대 Radius
    [SerializeField] private float _spawnMaxRadius;
    
    //스폰 주기
    [SerializeField] private float _spawnTimer = 1;

    //스폰한 몬스터 object pool
    
    
    private ObjectPool<GameObject> _rewardItempool;

    private Dictionary<SpawnType, ISpawnStrategy> _spawnStrategies;

    private List<MonsterSpawnerStrategy> _monsterSpawners;
    
    // 스폰 경과 시간
    private float _spawnElapsedTime = 0;
    

    override protected void Init()
    {
        base.Init();
        _spawnStrategies = new Dictionary<SpawnType, ISpawnStrategy>
        {
            { SpawnType.RewardItem, new RewardItemSpawnStrategy(_rewardDataSo)}
        };
        
        _monsterSpawners = new List<MonsterSpawnerStrategy>();
        foreach (var stageLevelData in stageDataSo.StageLevelDatas)
        {
            foreach (var monsterDataSo in stageLevelData.MonsterDataSos)
            {
                _monsterSpawners.Add(new MonsterSpawnerStrategy(monsterDataSo));
            }
            
        }
    }
    
    void Start()
    {
        _spawnElapsedTime = 0;
    }
    
    void Update()
    {
        if(_player == null || GameManager.Instance.IsGameEnd())
            return;

        for (int i = 0; i < _monsterSpawners.Count; i++)
        {
            _monsterSpawners[i].Update();
        }
        
        _spawnElapsedTime += Time.deltaTime;
        if(_spawnElapsedTime < _spawnTimer)
        {
            return;
        }
        // 생성 경과 시간이 생성 시간보다 커지면 0으로 초기화
        _spawnElapsedTime = 0;
        var monster = _spawnStrategies[SpawnType.Monster].SpawnObject();
        monster.transform.position = GetspawnpositionOnPlayer();
    }
    
    public ISpawnStrategy GetSpawnStrategy(SpawnType spawnType)
    {
        return _spawnStrategies[spawnType];
    }
    
    private Vector2 GetspawnpositionOnPlayer()
    { 
        //플레이어 중심으로 원을 그려서 그 주변에 랜덤으로 몬스터 생성
        Vector2 randomPosition = Random.insideUnitCircle.normalized * Random.Range(_spawnMinRadius, _spawnMaxRadius);
        // 플레이어의 위치를 더해서 플레이어의 중심으로 해당 포지션을 구한다
        randomPosition.x += _player.transform.position.x;
        randomPosition.y += _player.transform.position.y;

        return randomPosition;
    }
    
  
    
    //Scene 뷰에 반경 원을 그려주는 유니티 함수
    private void OnDrawGizmos()
    {
        if (_player == null)
            return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(_player.transform.position, _spawnMinRadius);
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(_player.transform.position, _spawnMaxRadius);
    }
}
