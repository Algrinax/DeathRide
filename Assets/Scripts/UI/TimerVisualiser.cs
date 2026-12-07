using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TimerVisualiser : MonoBehaviour
{

   [SerializeField] private TextMeshProUGUI text;
   [SerializeField] protected TextMeshProUGUI warningText;
    private int seconds;
    private int minutes;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        warningText.gameObject.SetActive(false);
        InvokeRepeating(nameof(AttachTimer), 1, 1);
    }

    // Update is called once per frame
    void Update()
    {
        string sec = seconds.ToString();
        if(seconds <= 9)
        {
            sec = "0" + sec;
        }
        string min = minutes.ToString();
        if (minutes <= 9)
        {
            min = "0" + min;
        }
        text.text = min+":"+sec;


        if (SpawnerManager.instance.IsWaveIncoming() && !this.IsInvoking(nameof(CycleWarningText)))
        {
            InvokeRepeating(nameof(CycleWarningText), 0, 1);
            
        }
        if (!SpawnerManager.instance.IsWaveIncoming() && this.IsInvoking(nameof(CycleWarningText)))
        {
            CancelInvoke(nameof(CycleWarningText));
            warningText.gameObject.SetActive(false);

        }

    }

    public void AttachTimer()
    {
        Timer.instance.GetTime(out minutes, out seconds);
    }
    public void CycleWarningText()
    {
        
            if (warningText.gameObject.activeSelf)
            {
                warningText.gameObject.SetActive(false);
            }
            else
            {
            UIManagerSFX.instance.PlayWarningSound();
                warningText.gameObject.SetActive(true);
            }


          
        
    }
}
