using System;
using TMPro;
using UnityEngine;


public class UpgradeCardTooltip : MonoBehaviour
{

    public TextMeshProUGUI tmp;
    public string text;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tmp.text = text;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetText(string text)
    {
        this.text = text;
    }
}
