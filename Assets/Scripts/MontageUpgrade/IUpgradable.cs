using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public abstract class IUpgradable : MonoBehaviour 

    //интерфейс для апгрейдов которые мы покупаем 
    //у которых может быть очень разная реализация
   //технически тут могут быть не только апгрейды но и условный хил
{

    public virtual bool OnPurchase()
    {
        return true;
    }
    public virtual List<Cost> GetCosts()
    {
        return null;
    }

    public virtual Sprite GetCardArt()
    {
        return null;
    }

    public virtual string GetCardTitle()
    {
        return null;
    }

    public virtual string GetCardDescription()
    {
        return null;
    }

    public virtual bool ShouldBeInThePool()//хотим ли мы вообще видеть эту карточку
    //в генерируемом пуле, по какой либо причине
    {
        return true;
    }


}
