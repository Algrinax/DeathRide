using UnityEngine;

[CreateAssetMenu(fileName = "VehicleStats", menuName = "Scriptable Objects/VehicleStats")]
public class VehicleStats : ScriptableObject
{
    public float speed;
    public float accRate;
    public float health;
    public float steerAngle;
    public float steerSpeed;
    public float BreakTorque;
}
