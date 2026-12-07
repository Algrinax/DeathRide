using UnityEngine;


public class DefaultNPCMovement : MonoBehaviour, INPCMovement
{
    [SerializeField] private float speed;
    [SerializeField] private Transform target;
    [SerializeField] private float accRate;
    private Rigidbody rb;
  

    public float GetSpeed()
    {
        return speed;
    }

    public Transform GetTarget()
    {
       return target;
    }

  

    public void SetSpeed(float speed)
    {
       this.speed = speed;
    }

    public void SetTarget(Transform target)
    {
       this.target = target;
    }
    public void SetAccRate(float accRate)
    {
        this.accRate = accRate;
    }
    public float GetAccRate ()
    { return this.accRate; }

    public void SetPlayerVehicleAsTarget()
    {
        var player = FindFirstObjectByType < VehicleMain>();
        this.target = player.transform;
    }

    void Update()
    {
        if (target == null) return;
        Vector3 vector = (target.position - transform.position).normalized;
        rb.MovePosition(this.transform.position + vector.normalized * speed*Time.deltaTime);
        rb.constraints = RigidbodyConstraints.None;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
       // rb.AddForce(vector *accRate/(rb.linearVelocity.magnitude+0.001f), ForceMode.Force);
       // if (rb.linearVelocity.magnitude >= speed)
       // {
        //    rb.linearVelocity = rb.linearVelocity.normalized * speed;
       // }

        
    
    }
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
}
