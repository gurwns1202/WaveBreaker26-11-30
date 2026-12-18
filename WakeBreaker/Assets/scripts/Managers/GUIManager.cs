using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GUIManager : Managers<GUIManager>
{

    public HUD GameHud;
    public GameStartCountDownPopup GameStartCountDownPopup;
    
    [SerializeField] private UIRegistrySo uiRegistrySo;
    
    private Dictionary<Type, GameObject> uiPrefabs = new Dictionary<Type, GameObject>();

    public T Get<T>() where T : Component
    {
        if (uiPrefabs.TryGetValue(typeof(T), out var cashed))
            return cashed.GetComponent<T>();

        var prefab = uiRegistrySo.GetPrefab<T>();
        if (prefab == null)
            return null;
        var ui = Instantiate(prefab);
        uiPrefabs.Add(typeof(T),ui.gameObject);
        return null;
    }
    
}
