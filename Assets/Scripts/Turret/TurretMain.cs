using UnityEngine;

public class TurretMain : WeaponAbstractClass,AffectedByFlamingBullets
{
    private TargetFind targetFind;
    private TurretRotate rotate;
    private TurretFire fire;
    [SerializeField] private TurretStats stats;
    [SerializeField] private FlamingBulletsStats flamingStats;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Reload();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
 
    private void FixedUpdate()
    {
        rotate.SetTargetTransform(targetFind.GetTarget());
        fire.SetFireOK(rotate.GetFireOK());
        fire.SetTarget(targetFind.GetTarget());
    }
    public void AttachFlamingBulletsDevice()
    {
        var flamingBulletsDevice = FindAnyObjectByType<FlamingBulletsDevice>();
        if (flamingBulletsDevice != null && flamingBulletsDevice.enabled)
        {
            flamingStats = flamingBulletsDevice.GetStats();
        }
    }



    override
        public void Reload()
    {


        AttachFlamingBulletsDevice();

        targetFind = GetComponent<TargetFind>();
        if (targetFind != null)
        {
            targetFind.SetDetectionRange(stats.detectionRange);
        }
        rotate = GetComponent<TurretRotate>();
        if (rotate != null)
        {
            rotate.SetFireAngle(stats.fireAngle);
            rotate.SetRotationSpeed(stats.rotationSpeed);
            rotate.SetTargetTransform(targetFind.GetTarget());
        }
        fire = GetComponent<TurretFire>();
        if (fire != null)
        {
            fire.SetDamage(stats.damagePerTick);
            float delay = 0;
            if (flamingStats != null)
                delay = flamingStats.reloadDelay;
            fire.SetTickTime(stats.tickTime + delay);


            if (flamingStats != null && flamingStats.stacks > 0)
            {
                fire.SetBurningStatusEffect(flamingStats.stacks, flamingStats.decayRate);

            }
        }


    }

}
