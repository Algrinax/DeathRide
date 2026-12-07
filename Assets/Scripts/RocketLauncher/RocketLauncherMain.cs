using UnityEngine;

public class RocketLauncherMain : WeaponAbstractClass
{
    private RocketLauncherFind targetFind;
    private TurretRotate rotate;
    private RocketLauncherFire fire;
    [SerializeField] private RocketLauncherStats stats;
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
    



    override
    public void Reload()
    {



        targetFind = GetComponent<RocketLauncherFind>();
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
        fire = GetComponent<RocketLauncherFire>();
        if (fire != null)
        {
            fire.SetBlastDamage(stats.blastDamage);
            fire.SetReloadTime(stats.reloadTime);
            fire.SetProjectileSpeed(stats.rocketSpeed);
            fire.SetBlastRadius(stats.blastRadius);

        }
    }

}
