using UnityEngine;

public class Explosion : MonoBehaviour
{
    public float blastRadius;
    public float blastDamage;
    private SphereCollider col;
    [SerializeField] private GameObject explosionPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        col.radius = blastRadius;
        explosionPrefab.transform.localScale =  Vector3.one*blastRadius/2;
        var vfx = explosionPrefab.GetComponent<ParticleSystem>();
        vfx.Play();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void Awake()
    {
        col = GetComponent<SphereCollider>();
        Debug.Log("Explosion occured");
        Destroy(gameObject, 1f);
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Enemy"))
        {
            if(other.GetComponent<AbstractNPCMain>() != null)   
            other.GetComponent<AbstractNPCMain>().SufferDamage(blastDamage);
            if(other.GetComponent<Rigidbody>() != null)
            other.GetComponent<Rigidbody>().AddExplosionForce(blastDamage*3000, this.transform.position, blastRadius);
        }
        if (other.CompareTag("Player"))
        {
            other.GetComponent<ReturnRigidBody>().ReturnRB().AddExplosionForce(blastDamage * 10000, this.transform.position, blastRadius);
        }
    }
    
}
