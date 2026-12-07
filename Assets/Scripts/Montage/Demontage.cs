using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Analytics;

public class Demontage : MonoBehaviour
{

    [SerializeField] private Keybinds keybinds;
    private UpgradeHandler upgradeHandler;
    private Inventory inventory;
    public bool demontageActive;
    private int selectionIndex;
    [SerializeField] private List<GameObject> demontageableObjects;
    private KeyCode escDemontageMode;
    private KeyCode switchDemontageSelection;
    private KeyCode confirmDemontageSelection;
    [SerializeField] private GameObject demontagePrompt;  
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        upgradeHandler = FindFirstObjectByType<UpgradeHandler>();
        inventory = FindFirstObjectByType<Inventory>();
        demontagePrompt.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(escDemontageMode) && demontageActive)
        {
            OnDemontageExit();
        }
    }
    public void OnDemontagePress()
    {
        UIManagerSFX.instance.OnButtonClick();
        demontageActive = true;
        demontagePrompt.SetActive(true);
        Debug.Log("Demontage Pressed");
        GetDemontageableObjects();
        StartCoroutine(SelectedObjectMarkUp());




    }
    public void OnDemontageExit()
    {
        UIManagerSFX.instance.OnButtonClick();
        demontageActive = false;
        demontagePrompt.SetActive(false);
        StopAllCoroutines();

        foreach(GameObject obj in demontageableObjects)
        {
            obj.GetComponent<GeneralMaterialsController>().OnObjectDeselected();
        }
    }
    public void Awake()
    {
        selectionIndex = 0;
        demontageActive = false;


        foreach(var keybind in keybinds.keybinds)
        {
            switch (keybind.action)
            {
                case Action.ConfirmDemontageChoice:
                    {
                        confirmDemontageSelection = keybind.keyCode;
                        break;
                    }
                case Action.SwitchDemontageSelection:
                    {
                        switchDemontageSelection = keybind.keyCode;
                        break;
                    }
                case Action.ExitDemontageState:
                    {
                        escDemontageMode = keybind.keyCode;
                        break;
                    }
            }
        }
    }
    public void GetDemontageableObjects()
    {
        demontageableObjects.Clear();

        demontageableObjects = upgradeHandler.GetPlacedObjects();

        Debug.Log("Current demObjects: " + demontageableObjects);
            
    }


    IEnumerator SelectedObjectMarkUp()
    {
        bool firstPass = true;
        Debug.Log("SelectedObjectMarkUp working");

        while(true)
        {
            if (Input.GetKeyDown(switchDemontageSelection) || firstPass)
            {
                UIManagerSFX.instance.OnButtonClick();
                firstPass = false;
                Debug.Log("Caught right key");
                selectionIndex++;
                if (selectionIndex >= demontageableObjects.Count)
                {
                    selectionIndex = 0;
                }

                var controller = demontageableObjects[selectionIndex].GetComponent<GeneralMaterialsController>();
                if (controller == null)
                {
                    Debug.Log("Haven't found a controller");
                }
                else
                {
                    controller.OnObjectSelected();
                }

                for (int i = 0; i < demontageableObjects.Count; i++)
                {
                    if (i == selectionIndex)
                        continue;
                    demontageableObjects[i].GetComponent<GeneralMaterialsController>().OnObjectDeselected();
                }

            }

            if (Input.GetKeyDown(confirmDemontageSelection) && demontageActive)
            {
               
                Debug.Log("Destroying " + demontageableObjects[selectionIndex].name.ToString());
                Destroy(demontageableObjects[selectionIndex].gameObject);
                UIManagerSFX.instance.OnButtonClick();
                OnDemontageExit();
            }

            yield return null;
        }
      
    }

    
}
