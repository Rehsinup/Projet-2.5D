using UnityEngine;

public class ViewPlayerTransition : StateTransition
{
    TriggerViewPlayer _triggerViewPlayer;
    bool _view;

    public ViewPlayerTransition(StateAction to, TriggerViewPlayer triggerViewPlayer) : base(to)
    {
        _triggerViewPlayer = triggerViewPlayer;
    }

    protected override bool Check()
    {
        if (_triggerViewPlayer._playerInView)
        {
            return true;
        }
        return false;
    }
}
