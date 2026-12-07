using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUIManager : MonoBehaviour
{
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider vehicleVolumeSlider;
    [SerializeField] private Slider weaponNoiseSlider;
    [SerializeField] private Slider UINoiseSlider;
    [SerializeField] private RectTransform mainMenu;
    [SerializeField] private RectTransform settingsMenu;
    [SerializeField] private RectTransform credits;
    [SerializeField] private Keybinds keybinds;
    [SerializeField] private GlobalSettings globalSettings;
    [SerializeField] private AudioManager audioManager;
    private MainMenuState state;
    private KeyCode escKode;// да тут имеется в виду что это Esc ну мало ли мне взбредет в голову на 
    //другое забиндить
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        masterVolumeSlider.value = globalSettings.masterVolume;
        musicVolumeSlider.value = globalSettings.musicVolume;
        vehicleVolumeSlider.value = globalSettings.carNoiseVolume;
        weaponNoiseSlider.value = globalSettings.weaponNoiseVolume;
        UINoiseSlider.value = globalSettings.UIVolume;

        Debug.Log(globalSettings.masterVolume + " " + globalSettings.musicVolume);


    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(escKode))
        {
            OnEscCodePressed();
        }
       
    }
    private void Awake()
    {
       
        state = MainMenuState.Main;
        settingsMenu.gameObject.SetActive(false);
        mainMenu.gameObject.SetActive(true);
        credits.gameObject.SetActive(false) ;

        foreach (var keybind in keybinds.keybinds)
        {
            if(keybind.action == Action.Pause)
            {
                escKode = keybind.keyCode;
                return;
            }
        }
    }



    public void OnEscCodePressed()
    {

        UIManagerSFX.instance.OnButtonClick();

        if (state == MainMenuState.Settings)
        {
            state = MainMenuState.Main;
            settingsMenu.gameObject.SetActive(false);
            mainMenu.gameObject.SetActive(true);
            credits.gameObject.SetActive(false) ;

        }
        else if (state == MainMenuState.Main) 
        {
            OnApplicationQuit();
        }

        else if( state == MainMenuState.Credits) 
        {

            state = MainMenuState.Main;
            settingsMenu.gameObject.SetActive(false);
            mainMenu.gameObject.SetActive(true);
            credits.gameObject.SetActive(false);
        }
    }

    public void OnApplicationQuit()
    {
        Debug.Log("Exit called");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
     Application.Quit();
#endif
    }

    public void OnCredits()
    {
        state = MainMenuState.Credits;
        settingsMenu.gameObject.SetActive(false);
        mainMenu.gameObject.SetActive(false);
        credits.gameObject.SetActive(true);
    }


    public void OnPlay()
    {
        SceneManager.LoadScene("Action+Terrain");
    }
    public void OnSettings()
    {
        state = MainMenuState.Settings;
        settingsMenu.gameObject.SetActive(true);
        mainMenu.gameObject.SetActive(false);
    }


    public void ChangeVolume()
    {
        globalSettings.masterVolume = masterVolumeSlider.value;
        globalSettings.musicVolume = musicVolumeSlider.value;
        globalSettings.carNoiseVolume = vehicleVolumeSlider.value;
        globalSettings.weaponNoiseVolume = weaponNoiseSlider.value;
        globalSettings.UIVolume = UINoiseSlider.value;
        Debug.Log(globalSettings.masterVolume + " " + globalSettings.musicVolume);
        audioManager.SetVolumes();

    }
}

public enum MainMenuState
{
    Main,Settings,Credits
}


