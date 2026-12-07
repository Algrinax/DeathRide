using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "WeaponUpgradeStats", menuName = "Scriptable Objects/WeaponUpgradeStats")]
public class WeaponUpgradeStats : ScriptableObject
{
    [SerializeField] public GameObject weaponPrefab;//технически ап под ракетницу находится в самом префабе, но мб имеет смысл
    //выводить эти данные отдельно
    [SerializeField] public List<Cost> costs;
    [SerializeField] public Sprite cardArt;
    [SerializeField] public string upgradeTitle;
    [SerializeField] public string upgradeDescription;
    [SerializeField] public bool isUnique;// должна ли быть макс одна копия префаба


}
