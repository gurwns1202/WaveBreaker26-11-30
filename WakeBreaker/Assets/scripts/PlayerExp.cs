using UnityEngine;

public class PlayerExp : MonoBehaviour
{
    [SerializeField] private PlayerEXPProgressDataSo playerExpProgressDataSO;

    private int _exp;

    public int Exp => _exp;

   

    private int _level = 1;

    public int Level =>   _level;
   
    
   

    private bool IsMaxLevel()
    {
        foreach (var data in playerExpProgressDataSO.PlayerExpProgressDatas)
        {
            if (data.Level == _level)
            {
                return data.NeedExp < 0;
            }
        }
        return false;
    }
    
    public void AddExp(int exp)
    {
        if (IsMaxLevel())
            return;

        _exp += exp;

        var data = playerExpProgressDataSO.GetPlayerEXPProgressData(Level);
        if (data.HasValue && _exp >= data.Value.NeedExp)
        {
            _level++;
            _exp = 0;
        }
        Debug.Log($"Exp : {_exp}, Level: {_level}");
    }
    

}
