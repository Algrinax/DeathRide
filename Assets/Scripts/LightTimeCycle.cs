using UnityEngine;

public class LightTimeCycle : MonoBehaviour
{

    [SerializeField] private Quaternion startPhase;
    [SerializeField] private Quaternion endPhase;
    [SerializeField] private float endTime; //min*60/2, ò.å. 150
    private float reloadTime;
  
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.rotation = Quaternion.SlerpUnclamped(startPhase, endPhase, (-Time.time+reloadTime) / endTime);
    }
    private void Awake()
    {
        this.transform.rotation = startPhase;
        reloadTime = Time.time;
    }
}
