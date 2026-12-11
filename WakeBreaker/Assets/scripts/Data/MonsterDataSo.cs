using UnityEngine;
using UnityEngine.U2D.Animation;

[CreateAssetMenu(fileName = "MonsterData", menuName = "Data/Monster", order = 4)]
public class MonsterDataSo : ScriptableObject
{
    public int Hp;
    public int ATK;
    public GameObject Prefab;
    //보상 Exp GameObject
    public SpriteLibraryAsset _orcAsset;
    public SpriteLibraryAsset _bloodMonsterAsset;
}
