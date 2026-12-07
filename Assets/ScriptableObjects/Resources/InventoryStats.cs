using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "InventoryStats", menuName = "Scriptable Objects/InventoryStats")]
public class InventoryStats : ScriptableObject
{
   [SerializeField] public List<InventorySlotStruct> inventorySlots;
}
