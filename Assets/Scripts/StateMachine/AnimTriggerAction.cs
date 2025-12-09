using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimTriggerAction : StateAction
{
    Animator anim;
    string paramName;
    bool exitVal;
    float elapsed;
    float wait;

    public AnimTriggerAction(string name, Animator animator, string param, float delay = 0f) : base(name)
    {
        anim = animator;
        paramName = param;
        wait = delay;
    }

    public override void Init()
    {
        base.Init();
        elapsed = wait;

        if (elapsed <= 0)
            anim.SetTrigger(paramName);
    }

    public override void Run(float deltaTime)
    {
        if (elapsed <= 0) return;

        elapsed -= deltaTime;

        if (elapsed <= 0)
            anim.SetTrigger(paramName);
    }

}
