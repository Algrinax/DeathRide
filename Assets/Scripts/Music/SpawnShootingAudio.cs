using UnityEngine;

public class SpawnShootingAudio : MonoBehaviour
{

    [SerializeField] private AudioSource audioSource;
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

       var source =  Instantiate(audioSource);
        Destroy(source.gameObject,source.clip.length);
    }       
}
