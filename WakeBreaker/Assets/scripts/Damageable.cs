using System;
using UnityEngine;

public class Damageable : MonoBehaviour, IMonsterDataInitializer
{
[SerializeField] private int _currenthealth = 100;
[SerializeField] private int _maxHealth = 100;
[SerializeField] private float _invincibleTime = 0.7f;
[SerializeField] private RewardDataSo _rewardDataSo;
public bool IsDead => _currenthealth <= 0;
public bool IsInvincible => _invincibleTimer > 0; 

private Animator _animator;
private float _invincibleTimer;
    private void Start()
    {
        _currenthealth = _maxHealth; 
        _animator= GetComponent<Animator>();
        _invincibleTimer = 0;
    }

    private void Update()
    {
        if (_invincibleTimer > 0)
        {
            _invincibleTimer -= Time.deltaTime;
        }
    }

    public void Initialize(MonsterDataSo monsterDataSo)
    {
        _maxHealth = monsterDataSo.Hp;
        _currenthealth = monsterDataSo.Hp;
    }
    

    public void TakeDamage(int damage)
    {
        if (IsDead) return;
        //무적시간이면 데미지 X
        if (_invincibleTimer > 0)
            return;
        
        //Mathf.Clamp (현재 갱신할 값, 최솟값, 최대값 사이의 값으로 보정한다)
        _currenthealth = Mathf.Clamp(_currenthealth - damage, 0, _maxHealth);
        // 데미지를 받으면 무적 시간으로 초기화 한다
        _invincibleTimer = _invincibleTime;
        if (_animator != null)
        {
            _animator.SetTrigger(Constants.Hitstring);
        }
        
        if (_currenthealth <= 0)
        {
            OnDeath();
        }
    }

    private void OnDeath()
    {
        if (_rewardDataSo != null)
        {
            var rewardObject = SpawnManager.Instance.GetSpawnStrategy(SpawnManager.SpawnType.RewardItem)
                .SpawnObject();
            rewardObject.transform.position = transform.position;
        }
        if (gameObject.CompareTag("Enemy"))
        {
            SpawnManager.Instance.GetSpawnStrategy(SpawnManager.SpawnType.Monster)
                .Release(gameObject);
                
        }
        else
        {
            _animator.SetBool(Constants.Deathstring, true);
        }
    }
}
