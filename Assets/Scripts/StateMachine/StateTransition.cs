using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateTransition
{
    public virtual StateAction nextAction { get; protected set; }

    public bool isValid => Check();

    public StateTransition(StateAction action)
    {
        nextAction = action;
    }

    public virtual void Init()
    {

    }

    protected virtual bool Check()
    {
        return false;
    }
}
