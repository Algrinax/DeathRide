using UnityEngine;

public class ResourceEarthChecker : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Earth"))
        {
            GetComponentInParent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Earth"))
        {
            GetComponentInParent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
        }
    }
}
