using System;
using System.Collections;
using UnityEngine;

public class Damageable : MonoBehaviour, IMonsterDataInitializer
{
[SerializeField] private int _currenthealth = 100;
[SerializeField] private int _maxHealth = 100;
[SerializeField] private float _invincibleTime = 0.7f;
[SerializeField] private RewardDataSo _rewardDataSo;
[SerializeField] private float _deathAnimationTime = 0.5f;
[SerializeField] private float _fadeEffectTickTime = 0.05f;
public bool IsDead => _currenthealth <= 0;
public bool IsInvincible => _invincibleTimer > 0; 

private SpriteRenderer _renderer;
private Animator _animator;
private float _invincibleTimer;



    private void Start()
    {
        _currenthealth = _maxHealth; 
        _invincibleTimer = 0;
        if (gameObject.CompareTag("Player"))
        {
            var hud = GUIManager.Instance.Get<HUD>();
            hud.SetPlayerHealth( _currenthealth,  _maxHealth );
        }
        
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
        _renderer = GetComponent<SpriteRenderer>();
        _animator= GetComponent<Animator>();
        
        _maxHealth = monsterDataSo.Hp;
        _currenthealth = monsterDataSo.Hp;
        _renderer.color = new Color(1.0f, 1.0f, 1.0f, 1.0f);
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

        if (gameObject.CompareTag("Player"))
        {
            var hud = GUIManager.Instance.Get<HUD>();
            hud.SetPlayerHealth( _currenthealth,  _maxHealth );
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
            var rewardData = _rewardDataSo.GetRewardData();
            var rewardObject = PoolingManager.Instance.Get(rewardData.prefab);
            rewardObject.transform.position = transform.position;
        }
        if (gameObject.CompareTag("Enemy"))
        {
           StartCoroutine(OnDeathRoutine());
        }
        else
        {
            _animator.SetBool(Constants.Deathstring, true);
            LevelManager.Instance.GameOver();
        }
    }
    
    
    private IEnumerator OnDeathRoutine()
    {
        // Death 애니메이션 재생
        _animator.SetBool(Constants.Deathstring, true);
        //일정 초 동안 해당 코드의 작업을 멈춘다
        yield return new WaitForSeconds(_deathAnimationTime);
        
        //Fade 효과
        var c = _renderer.color;
        for (float alpha = 1f; alpha >= 0f; alpha -= 0.1f)
        {
            c.a = alpha;
            _renderer.color = c;
            yield return new WaitForSeconds(_fadeEffectTickTime);
        }
        yield return null;
        // PoolingManager에 자기 자신을 반환
        PoolingManager.Instance.Release(gameObject);
    }


}
