using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.Layouts;

[Serializable]
public class WeaponUpgrade :IUpgradable
{

    [SerializeField] private WeaponUpgradeStats weaponUpgradeStats;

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
       var inventory =  FindFirstObjectByType<Inventory>();
       if ( inventory != null && inventory.ExtractResources(GetCosts()))
        {

            Debug.Log("Sufficient resources. Proceeding to Upgrade Handler");
            var upgradeHandler = FindFirstObjectByType<UpgradeHandler>();
            if (upgradeHandler != null)
            {
                if( !upgradeHandler.NewWeaponEntry(weaponUpgradeStats.weaponPrefab))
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
        return weaponUpgradeStats.costs;
    }

    override
        public Sprite GetCardArt()
    {
        return weaponUpgradeStats.cardArt;
    }

    override
        public string GetCardTitle()
    {
        return weaponUpgradeStats.upgradeTitle;
    }

    override 
        public string GetCardDescription()
    {
        return weaponUpgradeStats.upgradeDescription;
    }

    override 
        public bool ShouldBeInThePool()
    {

        if(weaponUpgradeStats.isUnique)
        {

           return FindFirstObjectByType<UpgradeHandler>().UniqueEntryAvailable(weaponUpgradeStats.weaponPrefab.tag);
        }


        return true;
    }
}
