using UnityEngine;

[CreateAssetMenu(fileName = "TurretStats", menuName = "Scriptable Objects/TurretStats")]
public class TurretStats : ScriptableObject
{
    public float rotationSpeed;
    public float detectionRange;
    public float fireAngle;

    [Header ("DPS")]
    public float tickTime;
    public float damagePerTick;

}
