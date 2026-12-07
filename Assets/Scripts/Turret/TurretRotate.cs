using UnityEngine;

public class TurretRotate : MonoBehaviour
{
    [SerializeField] private AbstractNPCMain target;
    [SerializeField] private Transform turretTransform;
    [SerializeField] private Transform muzzleTransform;
    [SerializeField] private float rotationSpeed; // в градусах/секунды
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [ SerializeField] private bool fireOK;
    [SerializeField] private float fireAngle;
    void Start()
    {
        
    }
    private void Awake()
    {
        fireOK = false;
    }
    // Update is called once per frame
    void Update()
    {
        float angle = CalculateAngle();
       

        if (angle > 0)
        {
            if (angle <= rotationSpeed * Time.deltaTime)
                turretTransform.Rotate(0, angle, 0);
            else
                turretTransform.Rotate(0, rotationSpeed * Time.deltaTime, 0);
        }
        if (angle < 0)
        {
            if (angle >= rotationSpeed * Time.deltaTime)
                turretTransform.Rotate(0, angle, 0);
            else
                turretTransform.Rotate(0, -rotationSpeed * Time.deltaTime, 0);
        }

        if (Mathf.Abs(angle) <= fireAngle && target != null)
            fireOK = true;
        else
            fireOK = false;
    }
    public void SetTargetTransform( AbstractNPCMain tr)
    {
        target = tr;
    }
    public float CalculateAngle()
    {
        if (target == null) return 0;
        Vector3 turretMuzzle = muzzleTransform.position - turretTransform.position;
        Vector3 turretTarget = target.transform.position - turretTransform.position;
        turretMuzzle.y = 0; turretTarget.y = 0;
        float angle = Vector3.SignedAngle(turretMuzzle, turretTarget, Vector3.up);
        return angle;
    }

    public bool GetFireOK()
    {
        return fireOK;
    }
    public void SetFireAngle(float angle)
    {
        this.fireAngle = angle;
    }
    public void SetRotationSpeed( float speed)
    {
        this.rotationSpeed = speed;
    }
}
