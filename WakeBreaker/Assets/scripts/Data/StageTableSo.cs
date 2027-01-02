using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


[CreateAssetMenu(fileName="StageData", menuName="Data/Stage",order=3)]
public class StageTableSo : ScriptableObject
{
    public List<StageData>StageDatabases;
#if UNITY_EDITOR
     [ContextMenu("가상의 스테이지 데이터 10개 채우기")]
    private void FillStages()
    {
        StageDatabases = new List<StageData>
        {
            Create(1, "들판", "모험이 시작되는 평화로운 들판", StageMode.Easy, 1, 300, 100, 500),
            Create(2, "숲", "오크가 숨어 있는 울창한 숲", StageMode.Easy, 1, 300, 150, 700),
            Create(3, "강가", "물안개가 피어오르는 강가", StageMode.Easy, 2, 360, 200, 900),
            Create(4, "동굴", "빛이 닿지 않는 깊은 동굴", StageMode.Normal, 2, 420, 300, 1200),
            Create(5, "사막", "숨을 곳 없는 뜨거운 사막", StageMode.Normal, 3, 480, 400, 1500),
            Create(6, "늪지대", "발이 푹푹 빠지는 음산한 늪", StageMode.Normal, 3, 480, 500, 1800),
            Create(7, "설원", "눈보라가 몰아치는 설원", StageMode.Normal, 4, 540, 650, 2200),
            Create(8, "폐허", "몬스터가 점령한 옛 왕국", StageMode.Hard, 4, 600, 800, 2700),
            Create(9, "화산", "용암이 끓어오르는 화산", StageMode.Hard, 5, 600, 1000, 3300),
            Create(10, "마왕성", "마지막 결전이 기다리는 성", StageMode.Hard, 5, 600, 1300, 4000),
        };
        UnityEditor.EditorUtility.SetDirty(this);
        UnityEditor.AssetDatabase.SaveAssets();
    }

    public static StageData Create(int id, string stageName, string desc, StageMode mode,
        int level, int timer, int exp, int gold)
    {
        var orc = UnityEditor.AssetDatabase.LoadAssetAtPath<MonsterDataSo>("Assets/Data/Monsters/OrcMonsterData.asset");
        var blood =
            UnityEditor.AssetDatabase.LoadAssetAtPath<MonsterDataSo>("Assets/Data/Monsters/BloodMonsterData.asset");

        var first = new StageLevelData(1, 0, timer / 2f);
        first.MonsterDataSos.Add(orc);
        if (mode == StageMode.Hard) first.MonsterDataSos.Add(blood);

        var second = new StageLevelData(2, timer / 2f, timer);
        second.MonsterDataSos.Add(blood);
        if (mode != StageMode.Easy) second.MonsterDataSos.Add(orc);

        return new StageData
        {
            StageId = id,
            StageName = stageName,
            StageDescription = desc,
            StageMode = mode,
            StageLevel = level,
            StageTimer = timer,
            StageLevelDatas = new List<StageLevelData> { first, second },
            StageRewardDatas = new List<StageRewardData>
            {
                new StageRewardData { RewardItemId = 1, RewardItemCount = exp },
                new StageRewardData { RewardItemId = 2, RewardItemCount = gold },
            }
        };
    }

    public static StageData GetDefaultStageData()
    {
        return Create(
            1, "들판", "모험이 시작되는 평화로운 들판", 
            StageMode.Easy, 1, 300, 100, 500);
    }
#endif
}

public enum StageMode
{
    Easy,
    Normal,
    Hard
}

[Serializable]
public class StageData
{
    public int StageId;
    public string StageName;
    public string StageDescription;
    public StageMode StageMode;
    public Sprite StageIcon;
    public int StageLevel;
    public int StageTimer = 600;
    public float StartCountDown = 3;
    public List<StageLevelData> StageLevelDatas = new List<StageLevelData>();
    public List<StageRewardData> StageRewardDatas = new List<StageRewardData>();
}

[Serializable]
public class StageRewardData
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