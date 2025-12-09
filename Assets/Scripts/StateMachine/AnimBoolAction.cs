using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimBoolAction : StateAction
{
    Animator anim;
    string paramName;
    bool exitVal;
    public AnimBoolAction(string name, Animator animator, string param, bool endVal = false) : base(name)
    {
        anim = animator;
        paramName = param;
        exitVal = endVal;
    }

    public override void Init()
    {
        base.Init();
        anim.SetBool(paramName, true);
    }

    public override void Exit()
    {
        base.Exit();
        anim.SetBool(paramName, exitVal);
    }

}
