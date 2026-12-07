using System.Runtime.CompilerServices;
using UnityEngine;

public class DrivingSoundManager : MonoBehaviour
{

    [SerializeField] private Rigidbody rb;
    private AudioSource audioSource;

    private const int maxSpeed = 15;//да это захардкожено, потом пофиксим
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if (audioSource != null)
        { audioSource.pitch = rb.linearVelocity.magnitude / maxSpeed;
            audioSource.volume = rb.linearVelocity.magnitude / maxSpeed;
        }
    }

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }
}
