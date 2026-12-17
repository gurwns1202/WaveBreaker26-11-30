using UnityEngine;
using UnityEngine.U2D.Animation;

[CreateAssetMenu(fileName = "MonsterData", menuName = "Data/Monster", order = 4)]
public class MonsterDataSo : ScriptableObject
{
    public int Id;
    public int Hp;
    public int ATK;
    public GameObject Prefab;
    public SpriteLibraryAsset SpriteLibraryAsset;
}
