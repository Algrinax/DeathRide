using UnityEngine;

public class UIManagerSFX : MonoBehaviour
{
    public static UIManagerSFX instance;


    [SerializeField] private AudioClip buttonClickSound;
    [SerializeField] private AudioClip sliderHoverSound;
    [SerializeField] private AudioClip resourcePickUpSound;
    [SerializeField] private AudioClip cardClickSound;
    [SerializeField] private AudioClip warningSound;
    [SerializeField] private AudioClip failedPurchaseSound;
    [SerializeField] private AudioClip endGameSound;

    [SerializeField] private AudioSource audioSourcePrefab; //чтобы не настраивать канал в микшер
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnButtonClick()
    {
        SpawnSound(buttonClickSound);
    }
    public void OnSliderHover()
    {
        SpawnSound(sliderHoverSound);
    }

    public void OnResourcePickUp()
    {
        SpawnSound(resourcePickUpSound);
    }
    public void OnCardClick() 
    {
        SpawnSound(cardClickSound);    
    }   

    public void OnFailedCardClick()
    {
        SpawnSound(failedPurchaseSound);
    }
    public void PlayWarningSound()
    {
        SpawnSound(warningSound);
    }

    public void OnEndGame()
    {
        SpawnSound(endGameSound);
    }

    public void SpawnSound(AudioClip sound)
    {

        var source = Instantiate(audioSourcePrefab);
        source.clip = sound;
        source.Play();
        Destroy(source.gameObject, source.clip.length);

    }
    private void Awake()
    {
        instance = this;
    }
}
