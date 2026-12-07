using UnityEngine;

public class MontageTooltip : MonoBehaviour
{


    [SerializeField] private GameObject tooltip;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tooltip.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            Debug.Log("prompt triggered");
            tooltip.gameObject.SetActive(true);
        }
    }
    public void OnTriggerExit(Collider other)
    {
       if(other.CompareTag("Player"))
        {
            tooltip.gameObject.SetActive(false);
        }
    }
}
