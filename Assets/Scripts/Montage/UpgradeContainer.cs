using System.Collections.Generic;
using UnityEngine;

public class UpgradeContainer : MonoBehaviour
{
    //класс для различных типов контейнеров
    [SerializeField] public List<GameObject> viewedCards;
    [SerializeField] public int cardAmount;
    public int currentCardAmount;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public virtual void GenerateAvailableUpgradePool()
    {

    }

    public void KillChildren()
    {

        foreach (Transform child in transform)
        {
            GameObject.Destroy(child.gameObject);
            viewedCards.Clear();
        }
    }
    public bool CardDeleted()
    {

        viewedCards.RemoveAll((GameObject obj) => obj == null);

        if (viewedCards.Count < currentCardAmount)
            return true;

        return false;
    }

    public void PaidRegenerate()
    {
        var inventory  = FindFirstObjectByType<Inventory>();

        List<Cost> costs = new List<Cost>();
        var cost = new Cost();
        cost.dropType = DropType.Scrap;
        cost.amount = 5;
        costs.Add(cost);    
        if( inventory != null && inventory.ExtractResources(costs))
        {
            GenerateAvailableUpgradePool();
        }
    }
}
