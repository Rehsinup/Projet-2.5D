using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateMachine
{
    public GameObject owner { get; set; }
    public bool isActive { get => run; set => SetActive(value); }
    public bool isPause { get => onPause; set => SetPause(value); }
    public bool runFixedUpdate { get; set; }
    StateAction currentAction;
    bool run;
    bool onPause = false;

    List<StateTransition> globalTransition;

    public StateMachine(StateAction firstAction)
    {
        currentAction = firstAction;
        globalTransition = new List<StateTransition>();
    }

    public void Update()
    {
        if (!isActive || onPause) 
            return;

        foreach (StateTransition trans in globalTransition)
        {
            if (trans.isValid)
            {
#if UNITY_EDITOR
                // Debug.Log(owner?.name + " / Global " + currentAction + " => " + trans.nextAction);
#endif
                currentAction.Exit();
                currentAction = trans.nextAction;
                currentAction.Init();
                return;
            }
        }

        currentAction.Run(Time.deltaTime);

        foreach(StateTransition trans in currentAction.transitions)
        {
            if (trans.isValid)
            {
#if UNITY_EDITOR
                //Debug.Log(owner?.name+" / "+currentAction + " => " + trans.nextAction);
#endif
                currentAction.Exit();
                currentAction = trans.nextAction;
                currentAction.Init();
                break;
            }
        }
    }

    public void FixedUpdate()
    {
        if ((!isActive || onPause) && !runFixedUpdate) 
            return;
        currentAction.FixedRun(Time.fixedDeltaTime);
    }

    void SetActive(bool val)
    {
        if (val == isActive) return;

        if (!isActive)
        {
            currentAction.Init();
        }
        else
        {
            currentAction.Exit();
        }

        run = val;
    }
    void SetPause(bool val)
    {
        onPause = val;
    }

    public void AddGlobalTransition(StateTransition trans)
    {
        globalTransition.Add(trans);
    }
    
}
