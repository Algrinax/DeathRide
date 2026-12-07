using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{

    


    const string musicVolume = "musicVolume";
    const string masterVolume = "masterVolume";
    const string vehicleNoiseVolume = "vehicleNoiseVolume";
    const string weaponNoiseVolume = "weaponNoiseVolume";
    const string enemyNoiseVolume = "enemyNoiseVolume";
    const string UIVolume = "UIVolume";


    [SerializeField] private AudioMixer mixer;
    [SerializeField] private GlobalSettings settings;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetVolumes();
    }

    // Update is called once per frame
    void Update()
    {
        
        if (PauseUIManager.instance != null && PauseUIManager.instance.paused != Paused.Active)
        {
            mixer.SetFloat(vehicleNoiseVolume, -80);
           
        }
        else
        {
            mixer.SetFloat(vehicleNoiseVolume, Mathf.Log10(settings.carNoiseVolume) * 20);
           
        }


        if(PauseUIManager.instance != null && (PauseUIManager.instance.paused != Paused.Active || ChangeScenes.instance.gameMode ==GameMode.Montage))
        {
            mixer.SetFloat(enemyNoiseVolume, -80);
        }
        else
        {
            mixer.SetFloat(enemyNoiseVolume, Mathf.Log10(settings.enemyNoiseVolume) * 20);
        }


    }

    private void Awake()
    {
       
    }


    public void SetVolumes()
    {

        mixer.SetFloat(musicVolume, Mathf.Log10(settings.musicVolume)*20);
        mixer.SetFloat(masterVolume, Mathf.Log10(settings.masterVolume)*20);
        mixer.SetFloat(vehicleNoiseVolume, Mathf.Log10(settings.carNoiseVolume) * 20);
        mixer.SetFloat(weaponNoiseVolume, Mathf.Log10(settings.weaponNoiseVolume)*20);
        mixer.SetFloat(enemyNoiseVolume, Mathf.Log10(settings.enemyNoiseVolume) * 20);
        mixer.SetFloat(UIVolume, Mathf.Log10(settings.UIVolume)*20);
    }

}
