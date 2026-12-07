using UnityEngine;

public class SpriteBillboard : MonoBehaviour
{
    private Camera mainCamera;
    [SerializeField] private float maxJitter;
    [SerializeField] private float jitterSpeed;
    private Vector3 OGPosition;
    private bool up;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       if (up)
        {
            if(transform.position.y+jitterSpeed*Time.deltaTime > OGPosition.y+maxJitter)
            {
                transform.position = new Vector3(transform.position.x,OGPosition.y+maxJitter,transform.position.z);
                up= false;
            }
            else
            {
                transform.position = new Vector3(transform.position.x, transform.position.y + jitterSpeed * Time.deltaTime, transform.position.z);
            }
        }
       else
        {
            if (transform.position.y - jitterSpeed * Time.deltaTime < OGPosition.y - maxJitter)
            {
                transform.position = new Vector3(transform.position.x, OGPosition.y - maxJitter, transform.position.z);
                up = true;
            }
            else
            {
                transform.position = new Vector3(transform.position.x, transform.position.y - jitterSpeed * Time.deltaTime, transform.position.z);
            }
        }
    }
    private void FixedUpdate()
    {
        if (mainCamera != null) { 
        transform.LookAt(mainCamera.transform.position);
        }
    }
    private void Awake()
    {
        var cam = FindAnyObjectByType<Camera>();
        if (cam.CompareTag("MainCamera"))
            mainCamera = cam;
        OGPosition = transform.position;
        up = true;
    }

    
}
