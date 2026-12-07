using UnityEditor;
using UnityEngine;

public class Timer : MonoBehaviour
{
    //синглтон
    public static Timer instance;

    private int minutes;
    private int seconds;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        if (instance == null)
        {
            instance = this;
        }
        else if (instance == this)
        {
            Destroy(gameObject);
        }


        InvokeRepeating(nameof(OnSecondPass), 1, 1);
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void Awake()
    {
        minutes = 0;
        seconds = 0;
    }

    public void GetTime(out  int minutes, out int seconds)//возвращает время
    {
        minutes = this.minutes;
        seconds = this.seconds;
    }

    public void GetTime(out int minutes)
    {
        minutes = this.minutes;
    }

    public void OnSecondPass()
    {
        seconds++;
        if(seconds == 60)
        {
            minutes++;
            seconds = 0;
        }
    }




}
