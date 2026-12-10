using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;


public class RewardItemSpawnStrategy : ISpawnStrategy
{
    
    private RewardDataSo  _rewardDataSo;
    
    //프리펩 별로 Object pool을 관리
    private Dictionary<int, ObjectPool<GameObject>> _objectpools =
        new Dictionary<int, ObjectPool<GameObject>>();

    private Dictionary<GameObject, int> _instanceToId = new Dictionary<GameObject, int>();

    public RewardItemSpawnStrategy(RewardDataSo rewardDataSo)
    {
        _rewardDataSo = rewardDataSo;
        
        foreach (var rewardData in _rewardDataSo.RewardDatas)
        {
            if (rewardData.prefab == null || _objectpools.ContainsKey(rewardData.Id))
            {
                continue;
            }
            _objectpools[rewardData.Id] = new ObjectPool<GameObject>(
                () => OnCreate(rewardData),
                OnGet,
                OnRelease);
        }
    }
    
    private GameObject OnCreate(RewardData rewardData)
    {
        
        var rewardObject =  Object.Instantiate(rewardData.prefab);
        _instanceToId.Add(rewardObject, rewardData.Id);
        return rewardObject;
    }
    
    private void OnGet(GameObject rewardItem)
    {
        rewardItem.SetActive(true);
    }

    private void OnRelease(GameObject rewardItem)
    {
        rewardItem.SetActive(false);
    }

    public GameObject SpawnObject()
    {
        var rewarData = _rewardDataSo.GetRewardData();
        if (_objectpools.ContainsKey(rewarData.Id))
        {
            return _objectpools[rewarData.Id].Get();
        }
        return null;
    }

    public void Release(GameObject rewardItem)
    {
        if (_instanceToId.ContainsKey(rewardItem))
        {
            var id = _instanceToId[rewardItem];
            _objectpools[id].Release(rewardItem);
            return;
        }
        rewardItem.SetActive(false);
    }
}