using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


[CreateAssetMenu(fileName="StageData", menuName="Data/Stage",order=3)]
public class StageDataSo : ScriptableObject
{
    public int StageTimer = 600;
    public float StartCountDown = 3;
    public List<StageLevelData> StageLevelDatas = new List<StageLevelData>();
    public List<StagRewardData> StageRewardDatas = new List<StagRewardData>();
    
}

[Serializable]
public class StagRewardData
{
    public int RewardItemId;
    public int RewardItemCount;
}


[Serializable]

public class StageLevelData
{
    public int Order = 0;
    public float StartTime = 0;
    public float EndTime = 0;
    public List<MonsterDataSo>MonsterDataSos = new List<MonsterDataSo>();
    

    public StageLevelData(int order, float startTime, float endTime)
    {
        Order = order;
        StartTime = startTime;
        EndTime = endTime;
        //MonsterDataSos.Clear();
    }
}