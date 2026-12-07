using System.Collections.Generic;
using UnityEngine;

public class ChangeScenes : MonoBehaviour
{
    public static ChangeScenes instance;
    [SerializeField] private Canvas actionUI;
    [SerializeField] private Canvas montageUI;
    [SerializeField] private Camera montageCamera;
    [SerializeField] private Camera actionCamera;
    [SerializeField] private Rigidbody vehicle;
    public GameMode gameMode;
    [SerializeField] private Transform montageSpawnPoint;
    [SerializeField] private Vector3 actionSpawnPointPos;
    private Quaternion actionSpawnPointRot;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void Awake()
    {
        instance = this;
        gameMode = GameMode.Action;
        montageCamera.enabled = false;
        montageUI.enabled =false;
        actionCamera.enabled = true;
        actionUI .enabled = true;
    }


    public void SwitchToMontage()
    {
        UIManagerSFX.instance.OnButtonClick();
        Time.timeScale = 0f;

        if (gameMode == GameMode.Montage)
        {
            return;
        }

        var radio = FindFirstObjectByType<Radio>();
        if (radio != null)
        {
            radio.PlayIdleSong();
        }

        gameMode = GameMode.Montage;
        montageCamera.enabled = true;
        actionCamera.enabled = false;
        actionUI .enabled = false;
        montageUI.enabled = true;
        actionSpawnPointPos = vehicle.transform.position;
        actionSpawnPointRot = vehicle.transform.rotation;
        TeleportVehicle(montageSpawnPoint.position, montageSpawnPoint.rotation);
        Debug.Log("Moved " + vehicle.ToString() + " to" + montageSpawnPoint.position);
        Debug.Log(vehicle.position);
       
    }

    public void SwitchToAction()
    {
        UIManagerSFX.instance.OnButtonClick();
        var demontage = FindFirstObjectByType<Demontage>();
        if(demontage != null  && demontage.demontageActive)
        {
            demontage.OnDemontageExit();
        }
        var radio = FindFirstObjectByType<Radio>();
        if (radio != null)
        {
            radio.PlayActionSong();
        }
        gameMode = GameMode.Action;
        montageCamera.enabled = false;
        montageUI.enabled = false;
        actionCamera.enabled = true;
        actionUI.enabled = true;
       TeleportVehicle(actionSpawnPointPos, actionSpawnPointRot);
        Debug.Log("Moved " + vehicle.ToString() + " to" + actionSpawnPointPos);
        Debug.Log(vehicle.transform.position);
       

        List<EnterMontage> montages = new List<EnterMontage>(FindObjectsByType<EnterMontage>(FindObjectsSortMode.None));
        foreach (var montage in montages)
        {
            montage.CheckUsage();
        }

        List<WeaponAbstractClass> weapons = new List<WeaponAbstractClass>(FindObjectsByType<WeaponAbstractClass>(FindObjectsSortMode.None));

        foreach (var weapon in weapons)
        {
            weapon.Reload();
        }
        Physics.SyncTransforms();
        Time.timeScale = 1f;

    }





    public void TeleportVehicle(Vector3 pos, Quaternion rot)
    {

      
            vehicle.transform.position = pos;
            vehicle.transform.rotation = rot;
        

    }
 
}

public enum GameMode
{
    Action,Montage
}