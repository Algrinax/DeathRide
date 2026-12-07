using UnityEngine;

[CreateAssetMenu(fileName = "DefaultNPCStats", menuName = "Scriptable Objects/DefaultNPCStats")]
public class DefaultNPCStats : ScriptableObject
{
    public float speed;
    public float accRate;
    public float contactDamage;
    public float damageTime;
    public float health;

    [Header("Drop")]
    [SerializeField] public Drop drop;
}
