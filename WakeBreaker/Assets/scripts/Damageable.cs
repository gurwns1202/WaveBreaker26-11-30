using System;
using UnityEngine;

public class Damageable : MonoBehaviour
{
[SerializeField] private int _currenthealth = 100;
[SerializeField] private int _maxHealth = 100;

    private void Start()
    {
        _currenthealth = _maxHealth; 
    }

public void TakeDamage(int damage)
    {
        _currenthealth -= damage;
        if (_currenthealth <= 0)
        {
            gameObject.SetActive(false);
            if (gameObject.CompareTag("Enemy"))
            {
                SpawnManager.Instance.ReleaseMonster(gameObject);
            }
        }
    }

}
