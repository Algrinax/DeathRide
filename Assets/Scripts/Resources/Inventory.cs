using System;
using System.Collections.Generic;
using UnityEngine;


public class Inventory : MonoBehaviour // технически это обертка над статами
{
    [SerializeField] private InventoryStats stats;
    [SerializeField] Dictionary<DropType, bool> slotTypeAvailable;
   [SerializeField] private List<InventorySlotStruct> slots;//короче чтобы из статсов подтянуть
    //базовые данные на авейке а дальше работать с этой штукой

    private void Awake()
    {
        foreach(var slot in stats.inventorySlots)
        {
            slot.currentCount = 0;
        }

            slotTypeAvailable = new Dictionary<DropType, bool>();
foreach (DropType dropType in Enum.GetValues(typeof(DropType)))
        {
            slotTypeAvailable[dropType] = true;
        }  




slots = new List<InventorySlotStruct>();
        foreach(var slot in stats.inventorySlots)
        {

            var newSlot = new InventorySlotStruct();
            newSlot.currentCount = slot.currentCount;
            newSlot.maxCount = slot.maxCount;
            newSlot.dropType = slot.dropType;

            slots.Add(newSlot);
        }
    }
    public void AddNewEntry(DropType dropType, float quantity)
    {
      for( int i =0; i<slots.Count;i++)
        {
            var slot = slots[i];
            if(slot.dropType == dropType)
            {
                
                slot.currentCount += quantity;
                if(slot.currentCount >= slot.maxCount)
                {
                    slot.currentCount = slot.maxCount;
                    slotTypeAvailable[slot.dropType] = false;
                }
            }
            slots[i] = slot;
        }
     
      
    }


    public bool SlotAvailable(DropType dropType)
    {
        return slotTypeAvailable[dropType];
    }
    public void Update()
    {
      //foreach( var slot in stats.inventorySlots)
       // {
        //    Debug.Log(slot.dropType +" "+slot.currentCount + "\n");
       // }
    }


    public void AddNewEntry( List<Cost> costList)
    {

        //переопределение под список

        foreach(var cost in costList)
        {


            for (int i = 0; i < slots.Count; i++)
            {
                var slot = slots[i];
                if (slot.dropType == cost.dropType)
                {

                    slot.currentCount += cost.amount;
                    if (slot.currentCount >= slot.maxCount)
                    {
                        slot.currentCount = slot.maxCount;
                        slotTypeAvailable[slot.dropType] = false;
                    }
                }
                slots[i] = slot;
            }



        }


    }

    public bool ExtractResources(List<Cost> costList)

        // вычитание ресурсов при покупке апгрейдов
    {
        //проверяем можно ли вычести в принципе

        Debug.Log("Trying to extract resources");
        foreach (var cost in costList)
        {
            foreach (var slot in slots)
            {
                if (cost.dropType == slot.dropType && cost.amount > slot.currentCount)
                {
                    //тип дропа совпадает но циферки не сходятся
                    Debug.Log("Not enough");
                    MontageLogger.instance.Log("Insufficient Resources. Consider Gaining More");
                    return false;
                }
            }
        }
            //если дошли досюда то зашибись, можем непосредственно вычитать
            foreach (var cost in costList)
            {
                foreach (var slot in slots)
                {
                    if (cost.dropType == slot.dropType )
                    {
                        slot.currentCount -= cost.amount;
                    slotTypeAvailable[slot.dropType] = true;
                       
                    }
                }

            }

            //ай гесс есть более аккуратный способ через транзакции но мне впадлу


        return true;
    }

    public void ExpandResourceLimit( Cost cost)
    {
        //если че в данном случае кост это  не цена а насколько и кого мы расширяем


        foreach(var slot in slots)
        {

            if (slot.dropType == cost.dropType)
            {
                slot.maxCount += cost.amount;
                slotTypeAvailable[slot.dropType] = true;
            }
        }
    }


    public List<InventorySlotStruct> GetSlots()
    {
        return slots;
    }
}
