using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "HealthRestoreStats", menuName = "Scriptable Objects/HealthRestoreStats")]
public class HealthRestoreStats : ScriptableObject
{


    [SerializeField] public float healthRestoreAmount;
    [SerializeField] public List<Cost> costs;
    [SerializeField] public Sprite cardArt;
    [SerializeField] public string upgradeTitle;
    [SerializeField] public string upgradeDescription;
}
