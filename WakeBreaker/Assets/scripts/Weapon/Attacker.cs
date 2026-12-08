using UnityEngine;


public class Attacker : MonoBehaviour , IMonsterDataInitializer
{
    private int _attack;

    public void Initialize(MonsterDataSo monsterDataSo)
    {
        _attack = monsterDataSo.ATK;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var Damageable = other.GetComponent<Damageable>();
        if (Damageable != null)
        {
            Damageable.TakeDamage(_attack);
        }
    }
}