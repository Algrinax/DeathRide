using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    public Image dropType;
    public TextMeshProUGUI dropTypeText;
     public TextMeshProUGUI currentCount;
     public TextMeshProUGUI maxCount;
    [SerializeField] InventorySlotStruct iss;
    [SerializeField] private ListOfDrops listOfDrops;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        dropTypeText.text = iss.dropType.ToString();
        this.dropType.sprite = GetCorrespondingDropTypeSprite(iss.dropType);
        this.currentCount.text = iss.currentCount.ToString();
        this.maxCount.text = iss.maxCount.ToString();
    }
   
    public void SetCurrentCount( float cc)
    {
        currentCount.text = cc.ToString();
    }
    public void SetMaxCount( float mc)
    {
        maxCount.text = mc.ToString();
    }
    public void SetInventorySlotStruct(InventorySlotStruct iss)
    {
        this.iss = iss;
        dropTypeText.text = iss.dropType.ToString();
        this.dropType.sprite = GetCorrespondingDropTypeSprite(iss.dropType);
        this.currentCount.text = iss.currentCount.ToString();
        this.maxCount.text = iss.maxCount.ToString();
    }
    public void FixedUpdate()
    {
    }

    public Sprite GetCorrespondingDropTypeSprite(DropType dropType)
    {
       foreach (var drop in listOfDrops.dropType)
        {
            if (dropType==drop)
            {
                return listOfDrops.sprites[listOfDrops.dropType.IndexOf(drop)];
                //раковальня конечно знатная но что поделать если юнити
                //не может сериализовать словарь<енум,спрайт> черт его дери
            }
        }
        return null;
    }
}
