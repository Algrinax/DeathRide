using System.Runtime.CompilerServices;
using UnityEngine;

public class LeaveDropOnDeath : MonoBehaviour
{
    [SerializeField] private Drop drop;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
   
    

    public void DeathDrop()
    {
        if (drop != null)
            Instantiate(drop, transform.position, transform.rotation);
    }

    public void SetDrop(Drop drop)
    {
        this.drop = drop;
    }
}
