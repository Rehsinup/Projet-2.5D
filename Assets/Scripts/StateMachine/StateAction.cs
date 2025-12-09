using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateAction
{
    string _name;
    public List<StateTransition> transitions { get; internal set; }

    public StateAction(string name)
    {
        _name = name;
        transitions = new List<StateTransition>();
    }

    public virtual void Init()
    {
        foreach(StateTransition trans in transitions)
        {
            trans.Init();
        }
    }

    public virtual void Exit()
    {

    }

    public virtual void Run(float deltaTime)
    {
        
    }

    public virtual void FixedRun(float fixedDeltaTime)
    {

    }

    public void AddTransition(StateTransition trans)
    {
        transitions.Add(trans);
    }

    public override string ToString()
    {
        return "Action " + _name;
    }
}
