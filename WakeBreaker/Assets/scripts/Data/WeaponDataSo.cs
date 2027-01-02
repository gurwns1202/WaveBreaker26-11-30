using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

[CreateAssetMenu(fileName = "WeaponData", menuName = "Data/Weapon")]
public class WeaponTableSo : ScriptableObject
{
    public List<WeaponData> WeaponDatabases;
}

[Serializable]

public class WeaponData
{
    public int WeaponId;
    public string WeaponName;
    public string WeaponEffectDesc;

    public WeaponGradeType weaponGradeType;
    public GameObject WeaponPrefeb;
    public Sprite WeaponIcon;
}



public enum WeaponGradeType
{
    Normal,
    Rare,
    Epic,
    Legendary
}