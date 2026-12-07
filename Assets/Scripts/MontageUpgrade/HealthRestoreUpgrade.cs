using System.Collections.Generic;
using UnityEngine;

public class HealthRestoreUpgrade :IUpgradable
{


    [SerializeField] private HealthRestoreStats healthUpgradeStats;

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

            Debug.Log("Sufficient resources. Proceeding to Upgrade Handler");
            var upgradeHandler = FindFirstObjectByType<UpgradeHandler>();
            if (upgradeHandler != null)
            {
                if(!upgradeHandler.RestoreHealth(healthUpgradeStats.healthRestoreAmount))
                {
                    inventory.AddNewEntry(GetCosts());
                    return false;
                }
                return true;
            }


        }
        return false;
    }

    override
    public List<Cost> GetCosts()
    {
        return healthUpgradeStats.costs;
    }

    override
        public Sprite GetCardArt()
    {
        return healthUpgradeStats.cardArt;
    }

    override
        public string GetCardTitle()
    {
        return healthUpgradeStats.upgradeTitle;
    }

    override
        public string GetCardDescription()
    {
        return healthUpgradeStats.upgradeDescription;
    }



}
