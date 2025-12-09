using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AlwaysTransition : StateTransition
{
    Action callback;
    public AlwaysTransition(StateAction action, Action fn = null) : base(action)
    {
        callback = fn;
    }

    public override void Init()
    {
        base.Init();
    }

    protected override bool Check()
    {
        return true;
    }
}
