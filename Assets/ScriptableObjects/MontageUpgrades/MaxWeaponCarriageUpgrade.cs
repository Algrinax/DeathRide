using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MaxWeaponCarriageUpgrade", menuName = "Scriptable Objects/MaxWeaponCarriageUpgrade")]
public class MaxWeaponCarriageUpgradeStats : ScriptableObject
{ 
    [SerializeField] public List<Cost> costs;
    [SerializeField] public Sprite cardArt;
    [SerializeField] public string upgradeTitle;
    [SerializeField] public string upgradeDescription;
}
