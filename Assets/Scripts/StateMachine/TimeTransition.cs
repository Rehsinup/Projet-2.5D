using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeTransition : StateTransition
{
    float elapsed;
    float duration;
    public TimeTransition(StateAction action, float maxTime) : base(action)
    {
        duration = maxTime;
    }

    public override void Init()
    {
        base.Init();
        elapsed = 0;
    }

    protected override bool Check()
    {
        elapsed += Time.deltaTime;
        return elapsed >= duration;
    }

}

//public class RandomTransition : StateTransition
//{

//    StateAction[] list;

//    float elapsed;
//    float duration;
//    public RandomTransition(StateAction[] actions, float maxTime) : base(null)
//    {
//        list = actions;
//        duration = maxTime;
//    }

//    public override void Init()
//    {
//        base.Init();
//        nextAction = list[Random.Range(0, list.Length)];
//        elapsed = 0;
//    }

//    protected override bool Check()
//    {
//        elapsed += Time.deltaTime;
//        return elapsed >= duration;
//    }

//}
