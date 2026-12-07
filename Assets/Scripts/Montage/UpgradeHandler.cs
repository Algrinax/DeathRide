using System.Collections.Generic;
using UnityEngine;

public class UpgradeHandler : MonoBehaviour
{
    [SerializeField] private List<WeaponDisposition> weaponAvailablePositions;
    [SerializeField] private  int maxWeaponCount;
    [SerializeField] private List<WeaponDisposition> deviceAvailablePositions;
    [SerializeField] private int maxDeviceCount;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public bool NewWeaponEntry(GameObject weaponPrefab)
    {
        Debug.Log("Trying to apply " + weaponPrefab.name);
        if (!WeaponSpaceAvailable())
        {
            MontageLogger.instance.Log("Max Weapon Carriage. Try Increasing Vehicle's Max Weapon Carriage");
            return false; }


        foreach (var position in weaponAvailablePositions) 
        {

            Debug.Log("position tag = " + position.weaponPosition.tag + " weapon tag = " + weaponPrefab.tag);
        
            if (position.weaponPrefab == null && position.weaponPosition.tag == weaponPrefab.tag)
            {

                var weapon = Instantiate(weaponPrefab, position.weaponPosition);
                position.weaponPrefab = weapon; //потом логику монтажа оружия надо будет переделать но пусть пока так

                if (weapon.GetComponent<Ram>() != null ) 
                {

                    Debug.Log("Ram found");
                weapon.GetComponent<Ram>().rb = GetComponent<Rigidbody>();
                
                
                }


                return true;
            }

        }

        MontageLogger.instance.Log("Some Weapon's Positions Are Usable Only For Specific Weapons");

        //если все занято то иди нахуй
        return false;
    }

    public void RemoveWeaponEntry(int index)
    {
        weaponAvailablePositions[index].weaponPrefab = null;
    }

    public GameObject GetSelectedWeapon(int index)
    {
        return weaponAvailablePositions[index].weaponPrefab;
    }

    public int GetWeaponPositionsCount()
    {
        return weaponAvailablePositions.Count;
    }

    public bool RestoreHealth(float amount)
    {

        

        var vehicleMain = GetComponent<VehicleMain>();
        if(vehicleMain != null) 
        
        {
        
           if(vehicleMain.IsMaxHealth())
            {
                MontageLogger.instance.Log("Vehicle Already Has Full Hull Tougness");
                return false;
            }


        vehicleMain.RestoreHealth(amount);
            return true;
        }


        return false;
    }

    public bool WeaponSpaceAvailable()
    {
        int counter = 0;

        foreach (var pos in  weaponAvailablePositions) 
        {
        
        if(pos.weaponPrefab !=null)
            {
                counter++;
            }

        }


        return counter<maxWeaponCount;
    }


    public bool DeviceSpaceAvailable()
    {
        int counter = 0;

        foreach (var pos in deviceAvailablePositions)
        {

            if (pos.weaponPrefab != null)
            {
                counter++;
            }

        }


        return counter < maxDeviceCount;
    }


    public bool NewDeviceEntry(GameObject devicePrefab)
    {

        Debug.Log("Trying to apply " + devicePrefab.name);
        if (!DeviceSpaceAvailable())
        {
            MontageLogger.instance.Log("Max Device Carriage. Try Increasing Vehicle's Max Device Carriage");
            return false;
        }


        foreach (var position in deviceAvailablePositions)
        {

            Debug.Log("position tag = " + position.weaponPosition.tag + " device tag = " + devicePrefab.tag);

            if (position.weaponPrefab == null && position.weaponPosition.tag == devicePrefab.tag)
            {

                var device = Instantiate(devicePrefab, position.weaponPosition);
                position.weaponPrefab = device; //потом логику монтажа оружия надо будет переделать но пусть пока так

                return true;
            }

        }


        MontageLogger.instance.Log("Max Device Carriage. Try Increasing Vehicle's Max Device Carriage");
        //если все занято то иди нахуй
        return false;



    }

    public List<GameObject> GetPlacedObjects()
    {
        var objects = new List<GameObject>();

        foreach(var obj in weaponAvailablePositions)
        {

            if(obj.weaponPrefab !=null)
            objects.Add(obj.weaponPrefab);
        }

        foreach (var obj in deviceAvailablePositions)
        {

            if (obj.weaponPrefab != null)
                objects.Add(obj.weaponPrefab);
        }

        return objects;
    }


    public bool ExpandMaxWeaponCount()
    {


        if(maxWeaponCount < weaponAvailablePositions.Count )
        {
            maxWeaponCount++;
            return true;
        }

        MontageLogger.instance.Log("This Vehicle Cannot Increase Maximum Weapon Carriage Due To Lack Of Available Space");
        return false;
    }
    public bool ExpandMaxWeaponCountAvailable()
    {

        return maxWeaponCount < weaponAvailablePositions.Count;
    }

    public bool UniqueEntryAvailable(string tag)//вернет false если tag совпадет с кем-нибудь на борту 
    {

        foreach( var obj in weaponAvailablePositions)
        {
            if (obj.weaponPrefab != null && obj.weaponPrefab.CompareTag(tag))
            {
               

                return false; }
        }
        foreach (var obj in deviceAvailablePositions)
        {
            if (obj.weaponPrefab != null && obj.weaponPrefab.CompareTag(tag))
            {
              
                return false; 
            }
        }

        return true;
    }
}
