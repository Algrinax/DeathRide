using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class SpawnerManager : MonoBehaviour
{
    public static SpawnerManager instance;


    [SerializeField] private List<TypeSpawnerPair> spawnerPairs;
    private Dictionary<SpawnerType, SpawnController> spawners;
 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach(var spawner in spawners.Values)
        {
          spawner.DisableSpawning();
        }

        InvokeRepeating(nameof(OnSecondPass), 0, 1); 
    }

    // Update is called once per frame
    void Update()
    {

        
        
           

    }
    private void Awake()
    {
       instance = this;

        spawners = new Dictionary<SpawnerType, SpawnController>();
        foreach( var spawnerPair in spawnerPairs)
        {
            spawners.Add(spawnerPair.SpawnerType, spawnerPair.spawner);
        }
    }


    public void SpawnWave(SpawnController spawner,int howMany)
    {
        spawner.SpawnNPC(howMany);
    }

    public void OnSecondPass()
    {

        int min, sec;
        Timer.instance.GetTime(out min, out sec);

        if (sec == 0)//это значит что началась новая минута, мы условно делим
                     //геймлуп на микроциклы по минуте
        {
            switch (min)
            {
                case 0:
                    {
                        var spawner = spawners[SpawnerType.BasicZombie_Scrap5];
                        spawner.SetSpawnRate(3);
                        spawner.EnableSpawning();
                        break;
                    }

                case 1:
                    {
                        var spawner = spawners[SpawnerType.BasicZombie_Scrap5];
                        SpawnWave(spawner, 10);
                        spawner.SetSpawnRate(4);
                        var gearSpawner = spawners[SpawnerType.BasicZombie_Gear1];
                        gearSpawner.EnableSpawning();
                        gearSpawner.SetSpawnRate(5);
                        SpawnWave(gearSpawner, 5);
                      
                        break;
                    }

                case 2:
                    {
                        var spawner = spawners[SpawnerType.BasicZombie_Scrap5];
                        var gearSpawner = spawners[SpawnerType.BasicZombie_Gear1];
                        SpawnWave(spawner, 15);
                        SpawnWave(gearSpawner, 10);
                        spawner.SetSpawnRate(3);
                        gearSpawner.SetSpawnRate(4);

                        break;
                    }
                case 3:
                    {

                        var spawner = spawners[SpawnerType.BasicZombie_Scrap5];
                        var gearSpawner = spawners[SpawnerType.BasicZombie_Gear1];
                        SpawnWave(spawner, 20);
                        SpawnWave(gearSpawner, 15);
                        spawner.SetSpawnRate(2);
                        gearSpawner.SetSpawnRate(3);
                        break;
                    }

                case 4: {

                        var spawner = spawners[SpawnerType.BasicZombie_Scrap5];
                        var gearSpawner = spawners[SpawnerType.BasicZombie_Gear1];
                        SpawnWave(spawner, 20);
                        SpawnWave(gearSpawner, 15);
                  
                        break; }

                    case 5:
                    {
                        PauseUIManager.instance.CallWinScreen();
                        GetComponent<GameCompletionCheck>().CompleteGame();
                        break;
                    }
                //на пятой минуте коллим гг
               





            }

        }


    }


    public bool IsWaveIncoming()//чтобы оповестить интерфейс
    {

        int sec, min;
        Timer.instance.GetTime(out min,out sec);
        if (sec >= 55)
            return true;
        else
            return false;

    }
}



[Serializable]
public enum SpawnerType
{
BasicZombie_Scrap5,BasicZombie_Gear1
}



[Serializable]
public class TypeSpawnerPair
{
    public SpawnerType SpawnerType;
    public SpawnController spawner;
}