using JetBrains.Annotations;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class RocketLauncherFind : MonoBehaviour
{
    [SerializeField] private GameObject muzzle;
    [SerializeField] private float detectionRange;
    [SerializeField] private AbstractNPCMain target;
    [SerializeField] private List<SpawnController> spawnControllers;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        FindTarget();
    }

    // Update is called once per frame
    void Update()
    {
        FindTarget();
    }
    private void Awake()
    {

        AssignSpawnControllers();


    }

    private void FixedUpdate()
    {

       

    }
    public void AssignSpawnControllers()
    {
        SpawnController[] spawnControllers = Object.FindObjectsByType<SpawnController>(FindObjectsSortMode.None);
        this.spawnControllers = new List<SpawnController>(spawnControllers);
    }

    public void FindTarget()
    {
        CheckDistance();
        if (target == null || target.IsDead() || !CheckLoS(target))
        {

            float bestResult =0;
            //серчим самое большое хп а не дистанцию

            foreach (var controller in spawnControllers)
            {
                foreach (var existingNPC in controller.GetExistingNPCs())
                {
                    if (existingNPC != null && !existingNPC.IsDead())
                    {
                        if ((existingNPC.transform.position - transform.position).magnitude <= detectionRange && existingNPC.GetCurrentHP()>bestResult && CheckLoS(existingNPC))
                        {
                            bestResult = existingNPC.GetCurrentHP();
                            target = existingNPC;
                        }
                    }

                }
            }

        }




    }

    public void CheckDistance()
    {
        if (target != null && !target.IsDead() && CheckLoS(target))
        {
            if ((target.transform.position - transform.position).magnitude > detectionRange)
                target = null;
        }
        else
            target = null;
    }

    public AbstractNPCMain GetTarget()
    {
        if (target != null)
            return target;
        else return null;
    }

    public void SetDetectionRange(float range)
    {
        this.detectionRange = range;
    }

    public bool CheckLoS(AbstractNPCMain target)
    {

        //идея в том что мы чекаем можно ли провести прямую линию до цели
        if (target == null)
            return false;
        var direction = target.transform.position - muzzle.transform.position;
        var hit = new RaycastHit();
        Debug.DrawRay(muzzle.transform.position, direction, Color.yellow);
         if (Physics.Raycast(muzzle.transform.position, direction, out hit))
        {
            if (hit.transform.gameObject.CompareTag("Enemy"))
            {
               // Debug.Log("true");
                return true;
            }
            else
            {
               // Debug.Log("false");
                return false; }
        }


        return false;
    }
}
