using UnityEngine;

public class DefaultNPCAnimator : MonoBehaviour
{

    [SerializeField] private GameObject mesh;
    [SerializeField] private Transform target;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(target !=null && mesh!=null)
        {
            mesh.transform.LookAt(target.position);
        }
    }

    public void SetAttacking(bool attacking)
    {
        var animator = mesh.GetComponentInChildren<Animator>();
        if(animator!=null)
        {
            animator.SetBool("Attacking", attacking);
        }
    }

    public void SetDead()
    {
        var animator = mesh.GetComponentInChildren<Animator>();
        if (animator!=null)
        {
            animator.SetBool("Dead", true);
        }    
    }
    public void SetPlayerAsTarget()
    {
        target = FindFirstObjectByType<VehicleMain>().gameObject.transform; 
    }
}
