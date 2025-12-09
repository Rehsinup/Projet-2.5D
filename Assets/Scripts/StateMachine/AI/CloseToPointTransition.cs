using UnityEngine;

public class CloseToPointTransition : StateTransition
{
    Transform _source;
    Transform _point;
    float _distanceThreshold;

    public CloseToPointTransition(StateAction to, Transform source, Transform point, float distance) : base(to)
    {
        _source = source;
        _point = point;
        _distanceThreshold = distance;
    }

    protected override bool Check()
    {
        float dist = Vector2.Distance(_source.position, _point.position);
        if (dist <= _distanceThreshold)
        {
            return true;
        }
        return false;
    }
}
