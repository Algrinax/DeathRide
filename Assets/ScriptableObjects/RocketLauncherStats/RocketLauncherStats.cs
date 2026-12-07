using UnityEngine;

[CreateAssetMenu(fileName = "RocketLauncherStats", menuName = "Scriptable Objects/RocketLauncherStats")]
public class RocketLauncherStats : ScriptableObject
{
    [Header("TurretStats")]
    public float rotationSpeed;
    public float detectionRange;
    public float fireAngle;

    [Header("RocketStats")]
    public float reloadTime;
    public float rocketSpeed;
    public float blastRadius;
    public float blastDamage;
}
