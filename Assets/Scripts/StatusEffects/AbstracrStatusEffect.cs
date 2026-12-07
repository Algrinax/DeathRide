using UnityEngine;

public class AbstractStatusEffect : MonoBehaviour
{

    
    public virtual StatusEffectsTypes GetStatusEffectType()
    { return StatusEffectsTypes.None;  }
}
