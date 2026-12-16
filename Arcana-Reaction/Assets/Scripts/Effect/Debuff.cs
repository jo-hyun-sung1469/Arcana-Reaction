using UnityEngine;

public abstract class Debuff : MonoBehaviour, IEffect
{
    public void UseEffect()
    {
        throw new System.NotImplementedException();
    }

    public void ActivateEffect()
    {
        throw new System.NotImplementedException();
    }

    public void RemoveEffect()
    {
        throw new System.NotImplementedException();
    }
}