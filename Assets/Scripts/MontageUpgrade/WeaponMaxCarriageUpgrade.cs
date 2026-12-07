using System.Collections.Generic;
using UnityEngine;

public class WeaponMaxCarriageUpgrade : IUpgradable
{
    [SerializeField] private MaxWeaponCarriageUpgradeStats stats;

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
        var handler = FindAnyObjectByType<UpgradeHandler>();
        if (inventory != null && inventory.ExtractResources(GetCosts()))
        {



           if(handler != null && handler.ExpandMaxWeaponCount())
            
            {
                return true;
            
            }
           else
            {
                inventory.AddNewEntry(GetCosts());
                return false;
            }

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

    override
        public bool ShouldBeInThePool()
    {

        return FindFirstObjectByType<UpgradeHandler>().ExpandMaxWeaponCountAvailable();
    }
}
