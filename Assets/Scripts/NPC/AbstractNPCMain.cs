using System;
using UnityEngine;
using UnityEngine.Rendering;


[Serializable]
public  class AbstractNPCMain :MonoBehaviour
{
   virtual public void SufferDamage( float damage)
    { }
    virtual public void SetPlayerVehicleTarget() { }
    virtual public void AddStatus(AbstractStatusEffect status) { }
    virtual public bool IsDead()
    { return false; }

    virtual public float GetCurrentHP()
    {
        return 0;
    }
}
