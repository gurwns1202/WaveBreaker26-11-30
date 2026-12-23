using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemDataSo", menuName = "Data/ItemDataSo")]
public class ItemDataSo : ScriptableObject
{
    public List<ItemData> ItemDatas;

    public ItemData GetItamData(int id)
    {
        foreach (var item in ItemDatas)
        {
            if (item.Id == id)
            {
                return item;
            }
        }
        return null;
    }
}


[System.Serializable]
public class ItemData
{
    public int Id;
    public string Name;
    public string Description;
    public Sprite Icon;
}
