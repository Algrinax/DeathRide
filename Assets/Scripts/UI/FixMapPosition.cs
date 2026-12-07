using UnityEngine;

public class FixMapPosition : MonoBehaviour
{

    [SerializeField] private Transform parent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.transform.Rotate( new Vector3(0,0,-parent.eulerAngles.y));
        Debug.Log("rotated on " + parent.eulerAngles.y);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
