using UnityEngine;

public class WayWardPoint : MonoBehaviour
{
    public float DestroyDelay;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(this.gameObject,DestroyDelay);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public Vector3 WayWardPointPosition() { return transform.position; }
}
