using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GUIManager : Managers<GUIManager>
{
    
    [SerializeField] private UIRegistrySo uiRegistrySo;
    
    private Dictionary<Type, Component> _uis = new Dictionary<Type, Component>();

    public T Get<T>() where T : Component
    {
        if (_uis.TryGetValue(typeof(T), out var cached))
            return (T)cached;
        
        var prefab = uiRegistrySo.GetPrefab<T>();
        if (prefab == null)
            return null;
        var ui = Instantiate(prefab, transform);
        _uis.Add(typeof(T),ui);
        return ui;
        
    }

    public T Show<T>() where T : Component
    {
        var ui = Get<T>();
        ui.transform.SetAsLastSibling();
        ui.gameObject.SetActive(true);
        return ui;
    }

    public void Hide<T>() where T : Component
    {
        if (_uis.TryGetValue(typeof(T), out var ui))
        {
            ui.gameObject.SetActive(false);
        }
    }
}
