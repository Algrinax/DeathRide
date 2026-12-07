using UnityEngine;

public class Rocket : MonoBehaviour
{

    public float blastRadius;
    public float blastDamage;
    public float speed;
    [SerializeField] private Explosion exp;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(new Vector3(speed, 0, 0) * Time.deltaTime, Space.Self); 
    }
    private void Awake()
    {
        Destroy(gameObject,10f);
    }
    private void OnTriggerEnter(Collider other)
    {
        if( other.CompareTag("Enemy") || other.CompareTag("Earth") || other.CompareTag("Wall"))
        {
            Explode();
           

        }
       
    }
    public void Explode()
    {
        var expl =Instantiate(exp,transform.position,transform.rotation);
        expl.blastDamage = blastDamage;
        expl.blastRadius = blastRadius;
        Destroy(gameObject);
    }

}
