using UnityEngine;

public interface INPCMovement
{
    void SetTarget(Transform target);
    Transform GetTarget();

    void SetSpeed(float speed);
    float GetSpeed();
}
