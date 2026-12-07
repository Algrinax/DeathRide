using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class RocketLauncherFire : MonoBehaviour
{
    [SerializeField] private Rocket rocket;
    [SerializeField] private Transform muzzle;
    [SerializeField] private bool fireOK;
    [SerializeField] private AbstractNPCMain target;


    [Header("Rocket Stats")]
    [SerializeField] private float blastRadius;
    [SerializeField] private float projectileSpeed;
    [SerializeField] private float ReloadTime;
    [SerializeField] private float BlastDamage;
   
    private float timer;
   // private Animator animator;
   // private float animatorAnimationSpeed = 0.833f;
    //да это захардкожено но что вы мне сделаете


   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //animator = GetComponentInChildren<Animator>();


    }
    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        //SetAnimatorShooting(fireOK);
        if (target == null || fireOK == false) return;

       
        if (timer >= ReloadTime)
        {

            RaycastHit hit;
           
           // if (Physics.Raycast(muzzle.position, muzzle.forward, out hit))
            //{
                //Debug.Log(hit.colliderEntityId);
                var r = Instantiate(rocket, muzzle.position, muzzle.rotation);
                Debug.Log("rocket launched");
                r.speed = projectileSpeed;
                r.blastDamage = BlastDamage;
                r.blastRadius = blastRadius;
                timer = 0;
           // }
        }      
    }



    public void SetFireOK(bool fireOK)
    {
        this.fireOK = fireOK;
    }
    public void SetTarget(AbstractNPCMain target)
    {
        this.target = target;
    }

    private void Awake()
    {
        timer = 0;
    }

    public void SetBlastDamage(float damagePerTick)
    {
        this.BlastDamage = damagePerTick;
    }
    public void SetReloadTime(float tickTime)
    {
        this.ReloadTime = tickTime;
    }
    public void SetBlastRadius(float radius)
    {
        this.blastRadius = radius;
    }
    public void SetProjectileSpeed(float speed)
    {
        this.projectileSpeed = speed;
    }
 


    // public void SetAnimatorSpeed(float tickTime)
    //  {
    //     animator.SetFloat("Speed", animatorAnimationSpeed / tickTime);
    //  }
    //  public void SetAnimatorShooting(bool fireOK)
    //  {
    //     animator.SetBool("Shooting", fireOK);
    // }
}
    
   
