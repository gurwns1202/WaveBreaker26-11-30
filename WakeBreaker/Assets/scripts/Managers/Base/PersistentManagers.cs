 using System;
 using UnityEngine;

 public class PersistentManagers<T> : MonoBehaviour  where T : Component
 {
     private static T _instance;
     public static T Instance 
     {
         get
         {
             if (_instance == null)
             {
                 _instance = Create();
             }
             return _instance;
         }
         
         
     }
     private static T Create()
     {
         var prefab = Resources.Load<T>("Managers/" + typeof(T).Name);
         if (prefab != null)
         {
             return Instantiate(prefab);
         }
         return new GameObject(typeof(T).Name).AddComponent<T>();
     }

     private void Awake()
     {
         if (_instance != null && _instance != this)
         {
             Destroy(gameObject);
             return;
         }
         _instance = GetComponent<T>();
         Init();
         DontDestroyOnLoad(this);
     }

     protected virtual void Init()
     {
         
     }
 }