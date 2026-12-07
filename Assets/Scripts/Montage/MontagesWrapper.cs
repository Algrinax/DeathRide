using System.Collections.Generic;
using UnityEngine;

public class MontagesWrapper : MonoBehaviour
{

    [SerializeField] private List<EnterMontage> montages;
    [SerializeField] private GameObject enterMontagePrompt;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enterMontagePrompt.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        enterMontagePrompt.SetActive(false);
        foreach (var montage in montages)
        {
            if (montage.IsTriggered() && !montage.IsUsed())
            {
                enterMontagePrompt.SetActive(true);
            }
        }
    }
}
