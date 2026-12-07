using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float time;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        transform.Translate(transform.forward * speed * Time.deltaTime,Space.World);
    }
    public void SetSpeed(float speed)
    {
        this.speed = speed;
    }
    public void SetTime(float time)
    { this.time = time;
        Destroy(gameObject, time);
    }
}
