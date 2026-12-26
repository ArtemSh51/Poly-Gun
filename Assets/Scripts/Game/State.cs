using UnityEngine;

public abstract class State : ScriptableObject
{
    public virtual void Enter() { }

    public virtual void Update() { }

    public virtual void Exit() { }
}
