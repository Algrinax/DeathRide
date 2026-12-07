using System.Collections.Generic;
using UnityEngine;

public class UtilityUpgradeContainer : UpgradeContainer
{


    //класс для контента оружейных опций контейнера
  
    [SerializeField] private UpgradeCard cardPrefab; //бланкет карта
    [SerializeField] private List<IUpgradable> upgradePool;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GenerateAvailableUpgradePool();
    }

    // Update is called once per frame
    void Update()
    {
        if(CardDeleted())
        {
            GenerateAvailableUpgradePool();
        }
    }

    override
        public void GenerateAvailableUpgradePool()
    {
        KillChildren();







        List<int> freeIndexes = new List<int>();

        for (int i = 0; i < upgradePool.Count; i++)
        {
            if (upgradePool[i].ShouldBeInThePool())
            freeIndexes.Add(i);
        }
        currentCardAmount = Mathf.Min(cardAmount, freeIndexes.Count);
        for (int i = 0; i < currentCardAmount; i++)

        {
            
            var card = Instantiate(cardPrefab, this.transform);
            var upgradeIndex = freeIndexes[Random.Range(0,freeIndexes.Count)];
            freeIndexes.Remove(upgradeIndex);
            card.SetUpgrade(upgradePool[upgradeIndex]);
            viewedCards.Add(card.gameObject);

        }
    }

    

    


}
