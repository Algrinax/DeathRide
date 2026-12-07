using UnityEngine;

public class VehicleFollow : MonoBehaviour
{
   public Transform vehicle;
   
    private Vector3 adjustment;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        adjustment= transform.position-vehicle.position;
        
        
    }

    // Update is called once per frame
    void Update()
    {
       

        transform.position=vehicle.position+adjustment;



    }
}
