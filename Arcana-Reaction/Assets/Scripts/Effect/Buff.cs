using UnityEngine;

public abstract class Buff : MonoBehaviour, IEffect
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