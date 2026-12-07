using UnityEngine;

public class GameCompletedPopUp : MonoBehaviour
{
    [SerializeField] GameCompleted gameCompleted;
    [SerializeField] RectTransform popUp;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Awake()
    {
       if(gameCompleted.gameCompleted)
        {
            popUp.gameObject.SetActive(true);
        }
       else
        { popUp.gameObject.SetActive(false);}
    }
}
