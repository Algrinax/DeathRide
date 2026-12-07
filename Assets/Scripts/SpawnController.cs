using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public class SpawnController : MonoBehaviour
{
    [SerializeField] private AbstractNPCMain NPC;//че создавать
    [SerializeField] private List<AbstractNPCMain> existingNPCs; //че уже есть в сцене
    [SerializeField] private GameObject cameraWrapper;
    private float radius;
    [SerializeField] private float spawnTime;
    [SerializeField] private float tooFarModifier;
    private Vector3 center;
    private float timer;
    private bool spawnOK;
    [SerializeField] private int maxActorsOnScene;
    //порядок считывания - с верхней левой точки по часовой стрелке
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        ClearGarbage();
        CalculateCenter();
        
        timer += Time.deltaTime;
        if (timer >= spawnTime && spawnOK)
        {
            SpawnNPC();
            timer = 0;
        }
        RelocateFarNPCs();
    }
   
    private void Awake()
    {
        spawnOK = true;
        CalculateCenter();
        CalculateRadius();
        timer = 0;
        
    }
  
    public void CalculateCenter()
    {
        var spawnPlane =cameraWrapper.GetComponentInChildren<SpawnPlane>();
        Vector3 sPlaneLocalPos = spawnPlane.transform.localPosition;
        Vector3 sPlaneWorldPos = cameraWrapper.transform.TransformPoint(sPlaneLocalPos);
        center = sPlaneWorldPos;
    }
    public void CalculateRadius()
    {
        var spawnPlane = cameraWrapper.GetComponentInChildren<SpawnPlane>();
        radius = spawnPlane.transform.localScale.x/2;
    }
    public void SpawnNPC()
    {


        if (existingNPCs.Count >= maxActorsOnScene)
            return;
        Vector3 randomVector = new Vector3 (UnityEngine.Random.value-UnityEngine.Random.value,0, UnityEngine.Random.value-UnityEngine.Random.value);
        randomVector.Normalize();
        randomVector *= radius;
        Vector3 spawnPoint = center + randomVector;
        spawnPoint.y = center.y;
        var newNPC = Instantiate(NPC, spawnPoint, Quaternion.identity);
        newNPC.SetPlayerVehicleTarget();
        existingNPCs.Add(newNPC);
    }

    public List<AbstractNPCMain> GetExistingNPCs()
    {
        return existingNPCs;
    }
    public void ClearGarbage()
    {
        existingNPCs.RemoveAll(npc => npc == null);
    }
    public void RelocateFarNPCs () // идея в том что если мобы
        //далеко угандохали мы их двигаем поближе к игроку
    {


        if (ChangeScenes.instance.gameMode == GameMode.Montage)
            return;
        foreach (var npc in existingNPCs) 
        {
            if (npc != null)
            {
                if((npc.transform.position-center).magnitude>=radius*tooFarModifier)
                {
                    Vector3 randomVector = new Vector3(UnityEngine.Random.value - UnityEngine.Random.value, 0, UnityEngine.Random.value - UnityEngine.Random.value);
                    randomVector.Normalize();
                    randomVector *= radius;
                    Vector3 spawnPoint = center + randomVector;
                    spawnPoint.y = center.y;
                    npc.transform.position = spawnPoint;
                }
            }

        }
    }



    public void SetSpawnRate(float spawnRate) // время спавна одного челика
    {
        this.spawnTime = spawnRate;
    }
    public void SpawnNPC(int howMany) //единоразово спавним такое-то количество
    {
      

       StartCoroutine(SpawnNPCWaveCoroutine(howMany));
        StopCoroutine(SpawnNPCWaveCoroutine(howMany));
    }

    public void DisableSpawning()
    {
        spawnOK = false;
    }
    public void EnableSpawning()
    {
        spawnOK = true;
    }

    IEnumerator SpawnNPCWaveCoroutine(int howMany)
    {
        for(int i = 0; i < howMany; i++)
        {

            SpawnNPC();
            yield return new WaitForSeconds(Time.deltaTime * 5);
        }



        
    }
}
