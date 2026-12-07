using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class NPCStatusEffectHandler : MonoBehaviour
{
    [SerializeField] private List<AbstractStatusEffect> effects;
    
 
   
    private AbstractNPCMain npcMain;
    [SerializeField] private ParticleSystem BurningParticleSystem;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        npcMain = GetComponent<AbstractNPCMain>();
    }

    // Update is called once per frame
    void Update()
    {
        //  var meshRenderer = GetComponentInChildren<MeshRenderer>();
        // meshRenderer.material = normalMaterial;
        
        
        foreach (AbstractStatusEffect effect in effects)
        {
            if (effect.GetStatusEffectType()==StatusEffectsTypes.Burning)
            {
                BurningParticleSystem.Play();
                Burning burning = ( Burning )effect;
               
              //  meshRenderer.material = burningMaterial;
                if(npcMain != null)
                {
                    npcMain.SufferDamage(burning.GetStacks()*Time.deltaTime);
                }
                if (burning.stacks <= 0)
                    burning.stacks = 0;
            }
        }
        if (!effects.Find( effect => effect.GetStatusEffectType() == StatusEffectsTypes.Burning ) )
        {
            BurningParticleSystem.Stop(true,ParticleSystemStopBehavior.StopEmitting);
        }
        ClearStatusesConflicts();
    }
    public void AddStatus(AbstractStatusEffect effect)
    {
       effects.Add(effect);



        ClearStatusesConflicts();
    }

    public void ClearStatusesConflicts()
    {
        effects.RemoveAll(obj => obj.GetStatusEffectType() == StatusEffectsTypes.None);
        effects.RemoveAll(obj => EmptyBurning(obj));
    }
    public bool EmptyBurning (AbstractStatusEffect obj)
    {
        if (obj.GetStatusEffectType() == StatusEffectsTypes.Burning)
        { var burning = (Burning)obj;
            if (burning.stacks <= 0)
                return true;
        
        }
        return false;


       

    }

    private void Awake()
    {
        BurningParticleSystem.Pause();
    }
}
