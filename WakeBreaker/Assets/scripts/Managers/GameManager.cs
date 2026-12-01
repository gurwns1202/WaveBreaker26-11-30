using UnityEngine;

public class GameManager : MonoBehaviour
{
    private static GameManager _instance;
    public static GameManager Instance => _instance;
    public Transform Player;
    
    private void Awake()
    {
        _instance = this;
    }
}
