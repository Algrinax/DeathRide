using UnityEngine;

public class WheelMeshTransform : MonoBehaviour
{
    private WheelCollider wheelCollider;

    void Start()
    {
        wheelCollider = GetComponentInParent<WheelCollider>();
    }

    void Update()
    {
        if (wheelCollider == null) return;

       
        Vector3 pos;
        Quaternion rot;
        wheelCollider.GetWorldPose(out pos, out rot);

        transform.position = pos;

        Vector3 eulerAngles = rot.eulerAngles;
        transform.rotation = Quaternion.Euler(eulerAngles);

    }
}