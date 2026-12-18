using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UIRegistry", menuName = "GUI/UIRegistrySo")]
public class UIRegistrySo : ScriptableObject
{
    public List<GameObject> UIPrefabs = new List<GameObject>();
    public T GetPrefab<T>() where T : Component
    {
        foreach (var prefab in UIPrefabs)
        {
            if (prefab != null && prefab.TryGetComponent<T>(out var ui) )
                return ui;
        }
        return null;
    }
}
