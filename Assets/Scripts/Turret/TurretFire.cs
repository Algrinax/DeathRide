using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class TurretFire : MonoBehaviour
{
    [SerializeField] private Bullet bullet;
    [SerializeField] private float projectileSpeed; // должно быть чета супер большое чтобы корректно работало
    [SerializeField] private List<Transform> muzzles;
    [SerializeField] private bool fireOK;
    [SerializeField] private AbstractNPCMain target;
    [SerializeField] private float tickTime;
    [SerializeField] private float damagePerTick;
    [SerializeField] private float projectileDisposition; // чтобы прожектиль чуть дальше летел
    private float timer;
    private Animator animator;
    private float  animatorAnimationSpeed = 0.833f;
    //да это захардкожено но что вы мне сделаете


    [Header("Burning Stats (if any)")]
    [SerializeField] private float stacks;
    [SerializeField] private float decayRate;
    [SerializeField] private Burning burning;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponentInChildren<Animator>();
       
       
    }
    // Update is called once per frame
    void Update()
    {
        SetAnimatorShooting(fireOK);
        if (target == null || fireOK == false) return;

            timer += Time.deltaTime;
        if (timer >=tickTime)
        {
           
            SetAnimatorSpeed(tickTime);
            target.SufferDamage(damagePerTick);



            // накладываем горение
            if(stacks!=0)
            {

                burning.stacks = stacks;
                burning.decayRate = decayRate;
                var newBurning = Instantiate(burning);
                target.AddStatus(newBurning);
                
            }




            //Debug.DrawLine(muzzles[0].position,target.transform.position,Color.yellow,0.1f);
            foreach (var muzzle in  muzzles)
            {
                RaycastHit hit;
                //Debug.DrawRay(muzzle.position, muzzle.forward,Color.yellow,0.5f);
                if (Physics.Raycast(muzzle.position, muzzle.forward, out hit))
                 {
                    //Debug.Log(hit.colliderEntityId);
                    float timeToExist = (hit.distance + projectileDisposition) / projectileSpeed;
                var bul = Instantiate(bullet, muzzle.position, muzzle.rotation);
                    bul.SetSpeed(projectileSpeed);
                    bul.SetTime(timeToExist);
                }
            }
            timer = 0;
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

    public void SetDamage(float damagePerTick)
    {
        this.damagePerTick = damagePerTick;
    }
    public void SetTickTime(float tickTime)
    {
        this.tickTime = tickTime;
    }

   public void SetBurningStatusEffect(float stacks, float decayRate)
    {
        this.stacks = stacks;
        this.decayRate = decayRate;
    }


  public void SetAnimatorSpeed(float tickTime)
    {
        animator.SetFloat("Speed", animatorAnimationSpeed / tickTime);
    }
    public void SetAnimatorShooting(bool fireOK)
    {
        animator.SetBool("Shooting", fireOK);
    }

    public bool GetFireOK() {
        return fireOK;
    }
    public float GetTickTime() {

        return tickTime;
    }
}
