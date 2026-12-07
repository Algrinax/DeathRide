using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseUIManager : MonoBehaviour
{



    [SerializeField] private AudioManager audioManager;
    [SerializeField] private GlobalSettings settings;
    [SerializeField] private Slider masterVolume;
    [SerializeField] private Slider musicVolume;
    [SerializeField] private Slider vehicleVolume;
    [SerializeField] private Slider weaponVolume;
    [SerializeField] private Slider enemyVolume;
    [SerializeField] private Slider UIVolume;
    public static PauseUIManager instance;
    [SerializeField] private Keybinds keybinds;
    private KeyCode pauseKey;
    public Paused paused;
    [SerializeField] private RectTransform pauseMenu;
    [SerializeField] private RectTransform deathMenu;
    [SerializeField] private RectTransform settingsMenu;
    [SerializeField] private RectTransform winMenu;
    [SerializeField] private Canvas actionCanvas;
    [SerializeField] private Canvas montageCanvas;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pauseMenu.gameObject.SetActive(false);
        deathMenu.gameObject.SetActive(false);
        settingsMenu.gameObject.SetActive(false);
        winMenu.gameObject.SetActive(false);

    }

    // Update is called once per frame
    void Update()
    {

        if(Input.GetKeyDown(pauseKey))
        {
            UIManagerSFX.instance.OnButtonClick();
            Debug.Log("pausekey was called");
            PressPauseButton();
        }
        
    }
    private void Awake()
    {


        instance = this;

        musicVolume.value = settings.musicVolume;
        masterVolume.value = settings.masterVolume;
        vehicleVolume.value = settings.carNoiseVolume;
        weaponVolume.value = settings.weaponNoiseVolume;
        enemyVolume.value = settings.enemyNoiseVolume;
        UIVolume.value = settings.UIVolume;
        paused = Paused.Active;
        foreach(var keybind in keybinds.keybinds) 
        {
            if(keybind.action == Action.Pause)
            {
                pauseKey = keybind.keyCode;
                Debug.Log("pausekey:" + pauseKey.ToString());
                return;
            }
        }
    }


    public void PressPauseButton()
        //зовем паузу
    {
 
        if (paused == Paused.Active)
            {
            Debug.Log("pauseMenuCalled");
                pauseMenu.gameObject.SetActive (true);


            if(actionCanvas.enabled)
            actionCanvas.enabled = false;

            if(montageCanvas.enabled)
                montageCanvas.enabled = false;

         
            deathMenu.gameObject.SetActive(false);
            settingsMenu.gameObject.SetActive(false);
            paused = Paused.Paused;
                Time.timeScale = 0;

            }


       else if (paused == Paused.Paused)
            {
            Resume();
            }

         else   if (paused == Paused.Settings)
            {


            paused = Paused.Paused;
            pauseMenu.gameObject.SetActive(true);
                settingsMenu.gameObject.SetActive(false);
            }
        else if(paused == Paused.Win)
        {
            ExitApplication();
        }
        else if (paused == Paused.Death)
        {
            ExitApplication();
        }
        

       
    }


    public  void CallDeathScreen()
    {
        UIManagerSFX.instance.OnEndGame();
        paused = Paused.Death;
        Time.timeScale = 0;
        deathMenu.gameObject.SetActive(true);

        pauseMenu.gameObject.SetActive(false);
        settingsMenu.gameObject.SetActive(false);

    }

    public void CallWinScreen()
    {
        UIManagerSFX.instance.OnEndGame();
        paused = Paused.Win;
        Time.timeScale = 0;
        deathMenu.gameObject.SetActive(false);

        pauseMenu.gameObject.SetActive(false);
        settingsMenu.gameObject.SetActive(false);

        winMenu.gameObject.SetActive(true);
    }

    public void CallSettingsScreen()
    {
        paused = Paused.Settings;
        Debug.Log("setttings called");
        settingsMenu.gameObject.SetActive(true);
        pauseMenu.gameObject.SetActive(false);
        deathMenu.gameObject.SetActive(false);


    }
    public void ExitApplication()
    {
        Debug.Log("Exit called");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
     Application.Quit();
#endif
    }
    public void Resume()
    {
        paused = Paused.Active;
        pauseMenu.gameObject.SetActive(false);
        deathMenu.gameObject.SetActive(false);
        settingsMenu.gameObject.SetActive(false);

        if(ChangeScenesIsAction())
        {
            Time.timeScale = 1;
            actionCanvas.enabled = true;
        }
        else
        {
            montageCanvas.enabled = true ;
        }
       

    }
    public void Restart()
    {
        Time.timeScale = 1;
        var scene = SceneManager.GetActiveScene();
         SceneManager.LoadScene(scene.name);
    }
    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }



    public bool ChangeScenesIsAction()
    {

        var changeScenes = ChangeScenes.instance;
        if (changeScenes != null && changeScenes.gameMode == GameMode.Action)
        {
            return true;
        }
        //иначе монтаж
        return false;
    }


    public void ChangeVolume()
    {
        settings.masterVolume = masterVolume.value;
        settings.musicVolume = musicVolume.value;
        settings.carNoiseVolume = vehicleVolume.value;
        settings.weaponNoiseVolume = weaponVolume.value;
        settings.enemyNoiseVolume = enemyVolume.value;
        settings.UIVolume = UIVolume.value;
        audioManager.SetVolumes();
    }
}

public enum Paused
{
    Active,Paused,Settings,Death,Win
        //Win пока что только для курсового, в фулл проекте этой хуйни
        //не будет
}
