using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.SceneManagement;

public class VehicleMain : MonoBehaviour 
{
    [SerializeField] private VehicleStats stats;
    [SerializeField] private float health;
    //пока что это пустой класс для взаимодействия с другими классами
    //потом придумаем че с этим делать
    private void Awake()    
    {
        var wheelControls = GetComponent<WheelControls>();
        wheelControls.accelerationRate = stats.accRate;
        wheelControls.speed = stats.speed;
        wheelControls.brakeTorque = stats.BreakTorque;
        wheelControls.steerAngle = stats.steerAngle;
        wheelControls.steeringSpeed = stats.steerSpeed;
        health = stats.health;
    }

    public void SufferDamage(float damage)
    {

        health -=damage;
        
        if ( health <= 0)
        {


            PauseUIManager.instance.CallDeathScreen();
            //var scene = SceneManager.GetActiveScene();
           // SceneManager.LoadScene(scene.name);
           
         
        }
    }
    public float GetCurrentHealth()
    {
        return health;
    }

    public void RestoreHealth(float amount)
    {
        health += amount;
        if ( health > stats.health)
        {
            health = stats.health;
        }
    }
        
    public bool IsMaxHealth()
    {
        if(health == stats.health) return true;
        return false;
    }

}
