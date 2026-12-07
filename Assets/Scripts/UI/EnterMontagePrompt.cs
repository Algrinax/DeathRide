using TMPro;
using UnityEngine;
using static System.Runtime.CompilerServices.RuntimeHelpers;

public class EnterMontagePrompt : MonoBehaviour
{
    [SerializeField] private Keybinds keybinds;
    [SerializeField] private TextMeshProUGUI text;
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
            if (keybind.action == Action.EnterMontage)
            {
                text.text = keybind.keyCode.ToString();
                return;
            }
        }

    }
}
