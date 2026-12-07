using System.Collections.Generic;
using UnityEngine;

public class DeviceUpgrade : IUpgradable
{
    [SerializeField] private DeviceUpgradeStats deviceStats;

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
                if (!upgradeHandler.NewDeviceEntry(deviceStats.devicePrefab))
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
        return deviceStats.costs;
    }

    override
        public Sprite GetCardArt()
    {
        return deviceStats.cardArt;
    }

    override
        public string GetCardTitle()
    {
        return deviceStats.upgradeTitle;
    }

    override
        public string GetCardDescription()
    {
        return deviceStats.upgradeDescription;
    }

    override
       public bool ShouldBeInThePool()
    {

        if (deviceStats.isUnique)
        {

            return FindFirstObjectByType<UpgradeHandler>().UniqueEntryAvailable(deviceStats.devicePrefab.tag);
        }


        return true;
    }
}
