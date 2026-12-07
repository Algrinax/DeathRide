using TMPro;
using UnityEngine;

public class DemontagePrompt : MonoBehaviour
{

    [SerializeField] private Keybinds keybinds;


    private KeyCode escDemontageMode;
    private KeyCode switchDemontageSelection;
    private KeyCode confirmDemontageSelection;

    [SerializeField] private TextMeshProUGUI escDem;
    [SerializeField] private TextMeshProUGUI switchDem;
    [SerializeField] private TextMeshProUGUI confirmDem;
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
        foreach (var keybind in keybinds.keybinds)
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




        escDem.text = escDemontageMode.ToString();
        switchDem.text = switchDemontageSelection.ToString();
        confirmDem.text = confirmDemontageSelection.ToString();
    }
}

