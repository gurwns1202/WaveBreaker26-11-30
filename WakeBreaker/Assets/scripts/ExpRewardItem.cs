using System;
using Unity.VisualScripting;
using UnityEngine;

public class ExpRewardItem : MonoBehaviour
{
    [SerializeField] private ExpDataSo expDataSo;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        var playerExp =  other.GetComponent<PlayerExp>();
        if (playerExp != null)
        {
            playerExp.AddExp(expDataSo.RewardExp);
            SpawnManager.Instance.GetSpawnStrategy(SpawnManager.SpawnType.RewardItem)
                .Release(gameObject);
        }
    }
}
