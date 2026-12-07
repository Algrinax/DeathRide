using UnityEngine;

public class ReturnRigidBody : MonoBehaviour
{
    [SerializeField] private Rigidbody body;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public Rigidbody ReturnRB()
    {
        return body;
    }
}
