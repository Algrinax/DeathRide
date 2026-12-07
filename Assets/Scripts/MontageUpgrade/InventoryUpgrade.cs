using System.Collections.Generic;
using UnityEngine;

public class InventoryUpgrade : IUpgradable
{


    [SerializeField] private InventoryExpandUpgradeStats stats;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    override
    public bool OnPurchase()
    {
        Debug.Log("Trying to find inventory");
        var inventory = FindFirstObjectByType<Inventory>();
        if (inventory != null && inventory.ExtractResources(GetCosts()))
        {
            inventory.ExpandResourceLimit(stats.InventoryExpanse);
            return true;

        }
        return false;
    }

    override
    public List<Cost> GetCosts()
    {
        return stats.costs;
    }

    override
        public Sprite GetCardArt()
    {
        return stats.cardArt;
    }

    override
        public string GetCardTitle()
    {
        return stats.upgradeTitle;
    }

    override
        public string GetCardDescription()
    {
        return stats.upgradeDescription;
    }





}
