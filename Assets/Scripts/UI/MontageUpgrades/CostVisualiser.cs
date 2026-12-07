using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CostVisualiser : MonoBehaviour
{

    public Image sprite;
    [SerializeField] private Cost cost;
    [SerializeField] private ListOfDrops listOfDrops;
    [SerializeField] private TextMeshProUGUI text;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        text.text = cost.amount.ToString();
       for (int i = 0; i< listOfDrops.dropType.Count; i++)
        {
            if(cost.dropType == listOfDrops.dropType[i])
            {
                sprite.sprite = listOfDrops.sprites[i];
                return;
            }    
        }


    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetCost(Cost cost)
    {
        this.cost = cost;
    }
}
