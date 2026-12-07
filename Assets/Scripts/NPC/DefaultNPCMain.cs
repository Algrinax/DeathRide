using JetBrains.Annotations;
using UnityEngine;

public class DefaultNPCMain : AbstractNPCMain
{
    [SerializeField] private CapsuleCollider meshCollider;
    [SerializeField] private CapsuleCollider triggerCollider;
    [SerializeField] private DefaultNPCStats stats;
    [SerializeField]private float health;
    [SerializeField] private NPCAudioManager npcAudioManager;
    private NPCStatusEffectHandler statusEffectHandler;
    private DefaultNPCAnimator animator;
    private DefaultNPCBehaviour behaviour;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var leaveDrop = GetComponent<LeaveDropOnDeath>();
        if (leaveDrop != null)
        {
            leaveDrop.SetDrop(stats.drop);
        }

        behaviour = GetComponent<DefaultNPCBehaviour>();

    }

    // Update is called once per frame
    void Update()
    {
       
        if (behaviour != null)
        {
            animator.SetAttacking(behaviour.IsAttacking());
            var movement = GetComponent<DefaultNPCMovement>();
            if (movement != null)
            {
                movement.enabled = !behaviour.IsAttacking();

                if(movement.enabled)
                {
                    npcAudioManager.EnableWalkingSound();
                }
                else
                {
                    npcAudioManager.DisableWalkingSound();
                }
            }
        }
        
        if (IsDead()&& GetComponent<Rigidbody>().linearVelocity.magnitude==0)
        {
            meshCollider.enabled = false;
           

            transform.position = new Vector3(transform.position.x,transform.position.y - 0.05f*Time.deltaTime,transform.position.z);
           // var rb = GetComponent<Rigidbody>();
            //rb.MovePosition(rb.position + new Vector3(transform.position.x, transform.position.y - 0.05f * Time.deltaTime, transform.position.z));
        }
    }

    private void Awake()
    {
     
        statusEffectHandler = GetComponent <NPCStatusEffectHandler>();
        animator = GetComponent<DefaultNPCAnimator>();
        if(animator != null)
        {
            animator.enabled = true;
            animator.SetPlayerAsTarget();
        }
        var movement = GetComponent <DefaultNPCMovement>();

        if (movement != null) {
            movement.SetSpeed(stats.speed);
            movement.SetAccRate(stats.accRate);
        }
        
        
        var behave = GetComponent<DefaultNPCBehaviour>();
         if (behave != null)
        {
            behave.SetContactDamage(stats.contactDamage);
            behave.damageTime = stats.damageTime;
        }
         health= stats.health;
       
    }
    override
        public void SufferDamage(float damage)
    {
        npcAudioManager.PlayDamagedSound();
        
        if (health < 0) return;
        health -= damage;
        if (health <= 0) {
            Debug.Log("Creature is dead");
            Death();
                }
    }
    public void Death()
    {
        npcAudioManager.PlayDeathSound();
        var leaveDrop = GetComponent<LeaveDropOnDeath>();
        leaveDrop.DeathDrop();
        animator.SetDead();
        Destroy(gameObject,10);
        var movement = GetComponent<DefaultNPCMovement>();
        if (movement != null)
        {
            movement.SetSpeed(0);
        }
       triggerCollider.enabled = false;
        //triggerCollider.enabled = false;
        //var rb = GetComponent<Rigidbody>();
       // if(rb != null)
        //rb.constraints = RigidbodyConstraints.FreezeAll;
        animator.enabled = false;
        behaviour.enabled = false;
    }
    override
        public void SetPlayerVehicleTarget()
    {
        var movement = GetComponent<DefaultNPCMovement>();
        movement.SetPlayerVehicleAsTarget();
    }



    override 
        public void AddStatus(AbstractStatusEffect status)
    {
        if( statusEffectHandler != null )
        {
            statusEffectHandler.AddStatus(status);
        }
    }

    override
    public bool IsDead()
    { if (health <= 0)
            return true;
        return false;
    }

    override 
        public float GetCurrentHP()
    {
        return this.health;
    }
}
