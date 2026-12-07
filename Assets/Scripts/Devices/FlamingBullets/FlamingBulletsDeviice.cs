using UnityEngine;

public class FlamingBulletsDevice : MonoBehaviour
{
    [SerializeField] private FlamingBulletsStats stats;
 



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

    }
    public FlamingBulletsStats GetStats()
    {
        return stats;
    }
}
