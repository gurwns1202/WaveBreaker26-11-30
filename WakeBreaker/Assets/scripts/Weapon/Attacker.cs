using System.Collections.Generic;
using UnityEngine;


public class Attacker : MonoBehaviour , IMonsterDataInitializer
{
    [SerializeField] private int _attack;
    [SerializeField] private List<string> tagFilter = new List<string>();
 
    public void Initialize(MonsterDataSo monsterDataSo)
    {
        _attack = monsterDataSo.ATK;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var Damageable = other.GetComponent<Damageable>();
        if (Damageable != null&& tagFilter.Contains(other.tag))
        {
            Damageable.TakeDamage(_attack);
        }
    }
}