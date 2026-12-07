using UnityEngine;

[System.Serializable]
public  class InventorySlotStruct // какой тип, сколько есть и сколько можно
    // утили штука чтобы остальной код проще писать было
{
    [SerializeField] public float maxCount;
    [SerializeField] public float currentCount;
    [SerializeField] public DropType dropType;
}
