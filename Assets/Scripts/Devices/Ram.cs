using UnityEngine;

public class Ram : MonoBehaviour
{
    private float onHitDamage;
    [SerializeField] private float speedToDamageCoefficient;
    [SerializeField] public Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        onHitDamage = 0;
    }

    // Update is called once per frame
    void Update()
    {
        onHitDamage = rb.linearVelocity.magnitude * speedToDamageCoefficient;
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            other.GetComponentInParent<AbstractNPCMain>().SufferDamage(onHitDamage);
            var rigidBody = other.GetComponent<ReturnRigidBody>().ReturnRB();
            if (rigidBody != null)
            {
               // Debug.Log("addedExpForce");
                rigidBody.AddExplosionForce(onHitDamage * 1000, this.transform.position, onHitDamage);
                rigidBody.AddExplosionForce(onHitDamage*4000,new Vector3(rigidBody.position.x, rigidBody.position.y-5,rigidBody.position.z),onHitDamage);
            }
            
        }
    }
}
