using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class DefaultNPCBehaviour : MonoBehaviour,INPCBehaviour
{


    [SerializeField] private float contactDamage;
    [SerializeField] NPCAudioManager audioManager;
    private CapsuleCollider triggerCollider;
    private bool dealDamage;
    private VehicleMain vehicleMain;
    public float damageTime;
    private float timer;

    public float GetContactDamage()
    {
        return contactDamage;
    }

    public void SetContactDamage(float damage)
    {
        this.contactDamage = damage;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
      
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= damageTime)
        {
            
            DealDamage();
            
                timer = 0 ;
        }

    }
    void Awake()
    {
        triggerCollider = GetComponentInChildren<CapsuleCollider>();
        dealDamage = false;
        vehicleMain = FindFirstObjectByType<VehicleMain>();
        timer = 0;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            dealDamage = true;
        }
        
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            dealDamage = false;
        }

    }

    public void FixedUpdate()
    {
        
    }

    public void DealDamage()
    {
        if (dealDamage)
        {
            audioManager.PlayAttackSound();
            vehicleMain.SufferDamage(contactDamage);
           
        }
    }    

    public bool IsAttacking()
    {
        return dealDamage;
    }
}
