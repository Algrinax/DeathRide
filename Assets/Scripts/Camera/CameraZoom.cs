using UnityEngine;

public class CameraZoom : MonoBehaviour
{
  
    [SerializeField] private float zoomSpeed;
    [SerializeField] private float minZoom;
    [SerializeField] private float maxZoom;
    private float currentLocalZ;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentLocalZ = 0;
    }

    // Update is called once per frame
    void Update()
    {
        float scroll = Input.mouseScrollDelta.y;
        if (scroll > 0)
        {
            //зумимся 
            transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, Mathf.Min(maxZoom, currentLocalZ +zoomSpeed * Time.deltaTime * scroll));
           
        }

        if (scroll <0)
        {

            transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, Mathf.Max(minZoom, currentLocalZ + zoomSpeed * Time.deltaTime * scroll));

        }
        currentLocalZ = transform.localPosition.z;


    }
}
