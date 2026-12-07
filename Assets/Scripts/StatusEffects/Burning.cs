using System;
using Unity.VisualScripting;
using UnityEngine;
[Serializable]
public class Burning : AbstractStatusEffect
{
    [SerializeField] public float stacks ;
    [SerializeField] public float decayRate; // затухание огня


    override
     public StatusEffectsTypes GetStatusEffectType()
    { return StatusEffectsTypes.Burning; }

    public float GetStacks()
    {
        return stacks;
    }
    public void AddStacks(float stacks)
    {
        this.stacks += stacks;
    }
    public void SetDecayRate(float decayRate)
    {
           this.decayRate = decayRate;
    }

    private void Update()
    {
        stacks -= Time.deltaTime *decayRate;
        if (stacks <= 0)
            Destroy(this.gameObject);
    }
}
