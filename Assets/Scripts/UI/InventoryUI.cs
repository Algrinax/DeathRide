using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{

    [SerializeField] private Inventory inventory;
    [SerializeField] private InventorySlot slotPrefab;
    [SerializeField] private List<InventorySlot> currentSlots;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (var slot in inventory.GetSlots())
        {
            var UIslot = Instantiate(slotPrefab, this.transform);
            UIslot.SetInventorySlotStruct(slot);
            currentSlots.Add(UIslot);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void FixedUpdate()
    {
      // for (int i=0;i<currentSlots.Count; i++)
      //  {
      //      currentSlots[i].SetInventorySlotStruct(stats.inventorySlots[i]);
      //  }
    }
    private void Awake()
    {
       currentSlots = new List<InventorySlot>();
    }
}
