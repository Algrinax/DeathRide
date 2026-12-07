using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

[Serializable]
public class Drop : MonoBehaviour
{
    [SerializeField] private DropType dropType;
    [SerializeField] private float dropAmount;
    [SerializeField] private float timeToExist;
    [SerializeField] private float magnetiseSpeed;
    private BoxCollider trigger;
    private Inventory inventory;
   

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
      
    }
    private void Awake()
    {
       
        inventory = FindFirstObjectByType<Inventory>();
        trigger = GetComponent<BoxCollider>();
        trigger.isTrigger = true;
        Destroy(gameObject, timeToExist);
        
    }
    private void OnTriggerEnter(Collider other)
    {


        if (other.CompareTag("PickUpResources") && inventory.SlotAvailable(dropType))
        {
            StartCoroutine(MoveToVehicle(other.transform, magnetiseSpeed));
        }



        if (other.CompareTag("Player"))
        {
          
            if (inventory != null && inventory.SlotAvailable(dropType))
            { inventory.AddNewEntry(dropType, dropAmount);
               Debug.Log("picked up" + dropAmount);
                UIManagerSFX.instance.OnResourcePickUp();
                Destroy(gameObject);
            }
            
        }
    }
    public void SetTimeToExist(float timeToExist)
    {
        this.timeToExist = timeToExist;
    }
    public void SetDropType(DropType dropType)
    {
        this.dropType = dropType;
    }    

    public DropType GetDropType()
    {
        return this.dropType;
    }
    public void SetDropAmount(float dropAmount)
    { this.dropAmount = dropAmount;}


    public IEnumerator MoveToVehicle( Transform targetTransform, float distance) // будет двигать к целевому обьекту
    {
        while (true)
        {
            Vector3 movement = targetTransform.position - this.transform.position;
            this.gameObject.transform.Translate(movement.normalized * distance * Time.deltaTime, Space.World);
            yield return null;
        }
       
    }
}
