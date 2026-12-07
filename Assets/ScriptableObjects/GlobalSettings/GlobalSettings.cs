using UnityEngine;

[CreateAssetMenu(fileName = "GlobalSettings", menuName = "Scriptable Objects/GlobalSettings")]
public class GlobalSettings : ScriptableObject
{


    [Header("Controls overall audio intensity")]
    public float masterVolume;

    [Header("Controls  music intensity specifically")]
    public float musicVolume;

    [Header("Controls car SFX")]
    public float carNoiseVolume;

    [Header("Controls weapon SFX")]
    public float weaponNoiseVolume;

    [Header("Controls NPC SFX")]
    public float enemyNoiseVolume;

    [Header("Controls UI SFX")]
    public float UIVolume;


}
