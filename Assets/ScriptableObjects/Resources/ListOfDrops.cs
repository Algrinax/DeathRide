using System.Collections.Generic;
using System.Data;
using UnityEngine;

[CreateAssetMenu(fileName = "ListOfDrops", menuName = "Scriptable Objects/ListOfDrops")]
public class ListOfDrops : ScriptableObject
{



    [Header("All elements should be put in a corresponding order")]
    [SerializeField] public List<DropType> dropType;
    [SerializeField] public List <Sprite> sprites;
}

