using UnityEngine;

public class NPCAudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource walking;
    [SerializeField] private AudioSource death;
    [SerializeField] private AudioSource attack;
    [SerializeField] private AudioSource sufferDamage;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

   public void EnableWalkingSound()
    {
        if(!walking.isPlaying)
        walking.Play();

    }
    public void DisableWalkingSound()
    {
        walking.Stop();
    }

    public void PlayDeathSound()
    {
        var ds = Instantiate(death,this.transform);
        Destroy(ds.gameObject, ds.clip.length);

    }
    public void PlayAttackSound()
    {
      var aSound = Instantiate(attack, this.transform);
        Destroy(aSound.gameObject, aSound.clip.length);
    }  
    public void PlayDamagedSound()
    {
        var daS = Instantiate(sufferDamage, this.transform);
        Destroy(daS.gameObject, daS.clip.length);
    }
}
