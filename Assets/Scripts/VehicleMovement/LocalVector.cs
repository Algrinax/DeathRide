using UnityEngine;

public class LocalVector : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
public Vector3 LocalVectorEuler()
    {
        return transform.rotation.eulerAngles;
    }
}
