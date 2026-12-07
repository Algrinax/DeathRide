using TMPro;
using UnityEngine;

public class EnterMontageTrigger : MonoBehaviour
{

    private bool triggered;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

  

    private void OnTriggerEnter(Collider other)
    {
        
        if (other.CompareTag("Player"))
        {
            triggered = true;
            Debug.Log("Montage triggered");
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            triggered = false;
        }
    }
    public bool IsTriggered()
    {
        return triggered;
    }
}
