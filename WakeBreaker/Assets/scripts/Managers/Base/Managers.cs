
using UnityEngine;


public class Managers<T> : MonoBehaviour
{
    private static T _instance;

    public static T Instance => _instance;

    private void Awake()
    {
        _instance = GetComponent<T>();
        Init();
        Debug.Log("[Managers] " + typeof(T).Name);
    }

    protected virtual void Init()
    {
        
    }
}    
