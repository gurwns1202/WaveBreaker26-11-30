using UnityEngine;

[CreateAssetMenu(fileName = "MonsterData", menuName = "Data/Monster", order = 4)]
public class MonsterDataSo : ScriptableObject
{
    public int Hp;
    public int ATK;
    public GameObject Prefab;
    
    
}
