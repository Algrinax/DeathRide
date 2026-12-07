using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "InventoryExpandUpgradeStatsa", menuName = "Scriptable Objects/InventoryExpandUpgradeStatsa")]
public class InventoryExpandUpgradeStats : ScriptableObject
{
    [SerializeField] public Cost InventoryExpanse;
    [SerializeField] public List<Cost> costs;
    [SerializeField] public Sprite cardArt;
    [SerializeField] public string upgradeTitle;
    [SerializeField] public string upgradeDescription;
}
