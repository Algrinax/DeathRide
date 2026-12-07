using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeCard : MonoBehaviour
{
    [SerializeField] private UpgradeCardTooltip tooltipPrefab;
    [SerializeField] private IUpgradable upgrade; //of some sorts
    private Image image;
    [SerializeField] private CostVisualiser costVisualiserPrefab;
    [SerializeField] private RectTransform costPlaceholder;
    [SerializeField] private TextMeshProUGUI cardTitle;
    
    private GameObject currentTooltip;
    //[SerializeField] private RectTransform tooltip;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
       // image.sprite = upgrade.GetCardArt();

        cardTitle.text = upgrade.GetCardTitle();
      

        if (upgrade != null)
        {
            foreach (var cost in upgrade.GetCosts())
            {
                var costVisualiser = Instantiate(costVisualiserPrefab, costPlaceholder);
                costVisualiser.SetCost(cost);
            }
        }


      

    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void Awake()
    {
        image = gameObject.GetComponent<Image>();
        currentTooltip = null;
    }

    public void Purchase()
    {
        Debug.Log("Click registered");


        if(upgrade.OnPurchase()) // хэндлер смог вставить апгрейд
        {

            UIManagerSFX.instance.OnCardClick();
            Debug.Log("Upgrade purchased successfully");
            Destroy(gameObject);
            if (currentTooltip != null)
            {
                Destroy(currentTooltip);
                currentTooltip = null;
            }
        }
        else 
        {
            UIManagerSFX.instance.OnFailedCardClick();
            Debug.Log("Some Error happened along the way");
        }


       
    }


    public void ShowTooltip()
    {
        var tooltip = Instantiate(tooltipPrefab, transform);
        tooltip.SetText(upgrade.GetCardDescription());
        //tooltip.GetComponent<RectTransform>().anchoredPosition = new Vector2(this.gameObject.GetComponent<RectTransform>().rect.width, this.gameObject.GetComponent<RectTransform>().rect.height);
        tooltip.GetComponent<RectTransform>().SetParent(GameObject.FindWithTag("MontageUI").transform, true);
        currentTooltip = tooltip.gameObject;

        
       // tooltip.gameObject.SetActive(true);
    }
    public void HideToolip()
    {
        Destroy(currentTooltip); 
       // tooltip.gameObject.SetActive(false);
    }

    public void SetUpgrade( IUpgradable upgrade)
    {
        this.upgrade = upgrade;
    }
    public void OnDestroy()
    {
        if (currentTooltip != null)
        {
            Destroy(currentTooltip);
            currentTooltip = null;
        }
    }

}
