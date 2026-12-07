using UnityEngine;

[CreateAssetMenu(fileName = "FlamingBulletsStats", menuName = "Scriptable Objects/FlamingBulletsStats")]
public class FlamingBulletsStats
    : ScriptableObject
{
    [Header("Stacks per Hit")]
    [SerializeField] public float stacks;

    [SerializeField] public float decayRate;

    [SerializeField] public float reloadDelay;
}
