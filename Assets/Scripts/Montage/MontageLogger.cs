using System.Collections;
using TMPro;
using UnityEngine;

public class MontageLogger : MonoBehaviour
{
    public static MontageLogger instance;
    [SerializeField] private RectTransform UItext;
    [SerializeField] private float delay;
    //класс чтобы показывать игорьку где он обьебался в монтажке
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
        UItext.gameObject.SetActive(false);
    }

    IEnumerator ShowMessage(string text)
    {

        UItext.GetComponentInChildren<TextMeshProUGUI>().text = text;
        UItext.gameObject.SetActive(true);
        yield return StartCoroutine(DiscloseMessage());
        
    }

    IEnumerator DiscloseMessage()
    {
        yield return new WaitForSecondsRealtime(delay);
        UItext.gameObject.SetActive(false);
        Debug.Log("message disclosed");
    }



    public void Log(string text)
    {
        StartCoroutine(ShowMessage(text));
    }
}
