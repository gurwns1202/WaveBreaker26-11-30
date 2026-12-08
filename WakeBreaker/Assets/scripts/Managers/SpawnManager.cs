using System;
using UnityEngine;
using UnityEngine.Pool;
using Random = UnityEngine.Random;

public class SpawnManager : Managers<SpawnManager>
{
 
    // 몬스터 Prefab
    [SerializeField]private MonsterDataSo _monsterDataSo;

    // Player 오브젝트
    [SerializeField] private GameObject _player;

    // 플레이어를 중심으로 몬스터를 스폰할 거리 최소 Radius
    [SerializeField] private float _spawnMinRadius;

    //플레이어를 중심으로 몬스터를 스폰한 최대 Radius
    [SerializeField] private float _spawnMaxRadius;
    
    //스폰 주기
    [SerializeField] private float _spawnTimer = 1;

    //스폰한 몬스터 object pool
    private ObjectPool<GameObject> _monsterpool;

    // 스폰 경과 시간
    private float _spawnElapsedTime = 0;
    

    override protected void Init()
    {
        base.Init();
        _monsterpool = new ObjectPool<GameObject>(OnCreateMonster,
            OnGetMonster, 
            OnReleaseMonster);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _spawnElapsedTime = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if(_player == null)
            return;
        _spawnElapsedTime += Time.deltaTime;
        if(_spawnElapsedTime < _spawnTimer)
        {
            return;
        }
        // 생성 경과 시간이 생성 시간보다 커지면 0으로 초기화
        _spawnElapsedTime = 0;
        var monster = _monsterpool.Get();
        monster.transform.position = GetspawnpositionOnPlayer();
    }

    private GameObject OnCreateMonster()
    {
        if (_monsterDataSo == null || _monsterDataSo.Prefab == null)   
            return null;
    //prefab을 동적으로 하이러라키에 생성해주는 코드    
    var enemy = Instantiate(_monsterDataSo.Prefab);
        return enemy;
    }

    private void OnGetMonster(GameObject monster)
    {
        monster.SetActive(true);

        var monsterDataInitializers = monster.GetComponents<IMonsterDataInitializer>();
        foreach (var initializer in monsterDataInitializers)
        {
            initializer.Initialize(_monsterDataSo);
        }
    }

    private void OnReleaseMonster(GameObject monster)
    {
        monster.SetActive(false);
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

    public void ReleaseMonster(GameObject monster)
    {
        _monsterpool.Release(monster);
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
