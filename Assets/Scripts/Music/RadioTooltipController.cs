using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class RadioTooltipController : MonoBehaviour
{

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
        text.text = "";
       
    }
    public void NewSongPlaying(string author,string track)
    {
       
        text.text = "Song: " + track + "\n" + "Artist: " + author;

      

    }
    

}
