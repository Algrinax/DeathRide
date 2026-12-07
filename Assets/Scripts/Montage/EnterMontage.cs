using System.Collections.Generic;
using UnityEngine;

public class EnterMontage : MonoBehaviour
{
    [SerializeField] private Keybinds keybinds;
    private EnterMontageTrigger trigger;
    private KeyCode keyCode;
    private bool startSinking;
   
    [SerializeField] private BoxCollider meshCollider;

    //ну монтажка уходит после использования поэтому вот да
    private bool wasUsed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        trigger = GetComponentInChildren<EnterMontageTrigger>();
        

    }

    // Update is called once per frame
    void Update()
    {
       if(trigger != null) 
        {

   
            if(startSinking)
            {
                transform.Translate(new Vector3(0, -3 *Time.deltaTime,0),Space.Self);
            }

        }

       

       EnterMontageCheck();
    }

    private void Awake()
    {
        wasUsed = false;
        startSinking = false;
        foreach (var keybind in keybinds.keybinds)
        {
            if (keybind.action == Action.EnterMontage)
            {
                keyCode = keybind.keyCode;
                return;
            }
        }
    }

    public void EnterMontageCheck()
    {
        if(trigger != null && trigger.IsTriggered() && Input.GetKeyDown(keyCode) && !wasUsed) 
        {

            ChangeScenes.instance.SwitchToMontage();
            wasUsed = true;
        }

    }

   public void CheckUsage()
    {
        if(wasUsed)
        {

            List<AbstractNPCMain> npcs = new List<AbstractNPCMain>(FindObjectsByType<AbstractNPCMain>(FindObjectsSortMode.None));

            foreach (AbstractNPCMain npc in npcs)
            {

                if ((npc.transform.position - this.transform.position).magnitude < 10)
                {
                    var dispose = npc.transform.position - this.transform.position;
                    npc.transform.Translate(dispose.normalized * 10, Space.World);
                }
            }
            startSinking = true;
            meshCollider.enabled = false;
            Destroy(gameObject, 5);
            
        }
    }

    public bool IsTriggered()
    {
        return trigger.IsTriggered();
    }
    public bool IsUsed()
    {
        return wasUsed;
    }
    
}
