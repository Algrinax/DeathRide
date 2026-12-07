using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GeneralMaterialsController : MonoBehaviour
{
    [Header("In editor those properties are filled but are unused")]
    [SerializeField] private List<Material> associatedMaterials;

    [SerializeField] private List<MeshRenderer> associatedMeshRenderers;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        associatedMaterials.Clear();
        foreach (var renderer in associatedMeshRenderers) 
        {
            associatedMaterials.Add(renderer.material);

        }

        foreach (var item in associatedMaterials)
        {
            item.color = Color.white;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnObjectSelected()
    { 
        Debug.Log(this.gameObject.name +" selected");
    foreach (Material mat in associatedMaterials) 
        
        { 
        
        StartCoroutine(CycleMaterialColor(mat));
        
        }
    
    }

    public void OnObjectDeselected()

    {

        Debug.Log("Deselection called");
        StopAllCoroutines();

        foreach (var item in associatedMaterials)
        {
            item.color = Color.white;   
        }
    }

    public void Awake()
    {
       
    }
    IEnumerator CycleMaterialColor( Material mat)
    {
        float startUpTime = Time.unscaledTime;
        while (true)
        {
           // Debug.Log("lerping the color");
            float ratio = Mathf.Sin((Time.unscaledTime-startUpTime)*3);
            ratio = ratio / 2 + 0.5f; //идея в том чтобы из [-1,1] сделать [0,1]

            mat.color = Color.Lerp(Color.white, Color.black, ratio);
            yield return null;
        }
      
    }
}
