using UnityEngine;

public class CarMeshJitter : MonoBehaviour
{

    [SerializeField] private float distancePerJitter;
    [SerializeField] private float jitterSpeed;
    [SerializeField] private GameObject parent;
  
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    { 

        if(PauseUIManager.instance == null || PauseUIManager.instance.paused == Paused.Active)
        transform.position = new Vector3(transform.position.x, Mathf.Sin(Time.unscaledTime * jitterSpeed) * distancePerJitter + +parent.transform.position.y, transform.position.z);
      

    }
    
}
