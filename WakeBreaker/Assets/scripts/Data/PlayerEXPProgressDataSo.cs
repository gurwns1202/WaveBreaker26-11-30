using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerEXPProgress", menuName = "Data/PlayerEXPProgress")]
public class PlayerEXPProgressDataSo : ScriptableObject
{
    public List<PlayerEXPProgressData> PlayerExpProgressDatas = new List<PlayerEXPProgressData>();

    
    public PlayerEXPProgressData? GetPlayerEXPProgressData(int level)
    {
        for(int i =  0; i < PlayerExpProgressDatas.Count; i++)
        {
            if (PlayerExpProgressDatas[i].Level == level)
            {
                return PlayerExpProgressDatas[i];
            }
        }

        return null;
    }
}

[Serializable]
public struct PlayerEXPProgressData
{
    public int Level;
    public int NeedExp;
    
}