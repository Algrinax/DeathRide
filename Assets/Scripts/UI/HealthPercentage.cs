using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class HealthPercentage : MonoBehaviour
{

    [SerializeField] private TextMeshProUGUI healthDescriptor;
    [SerializeField] private VehicleStats vehicleStats;
    [SerializeField] private RectTransform healthBar;
    private float currentHP;
    private float maxHP;
    private float healthBarLength;
    private VehicleMain vehicle;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        vehicle = FindFirstObjectByType<VehicleMain>();
        healthBarLength = healthBar.rect.width;
       // Debug.Log(healthBarLength);
    }

    // Update is called once per frame
    void Update()
    {
        ManageHealth();
    }

    public void ManageHealth()
    {
        currentHP = vehicle.GetCurrentHealth();
        maxHP = vehicleStats.health;
        healthDescriptor.text = currentHP + "/" + maxHP;
        healthBar.sizeDelta = new Vector2(healthBarLength * currentHP / maxHP, healthBar.rect.height);

    }




    
}
