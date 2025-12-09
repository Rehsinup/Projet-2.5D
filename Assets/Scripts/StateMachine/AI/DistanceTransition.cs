using Unity.VisualScripting;
using UnityEngine;

public class DistanceTransition : StateTransition
{
    Transform _source;
    Transform _target;
    float _distanceThresholdmax;
    float _distanceThresholdMin = -1;

    public DistanceTransition(StateAction to, Transform newSource,Transform target, float distance) : base(to)
    {
        _source = newSource;
        this._target = target;
        _distanceThresholdmax = distance;

    }

    public DistanceTransition(StateAction to, Transform newSource, Transform target, float distanceMin, float distanceMax) : base(to)
    {
        _source = newSource;
        this._target = target;
        _distanceThresholdmax = distanceMax;
        _distanceThresholdMin = distanceMin;

    }

    protected override bool Check()
    {
        Vector2 direction = _target.position - _source.position;
        direction.Normalize();


        if (_distanceThresholdMin >= 0)
        {
            Vector2 newPosA = _source.position + (Vector3)(direction * _distanceThresholdMin);
            float newdist = Vector2.Distance(newPosA, _target.position);

            Debug.DrawRay(newPosA, direction * newdist, Color.green);
            if (Physics2D.Raycast(newPosA, direction, newdist, LayerMask.GetMask("Player")))
            {
                return true;
            }
            return false;
        }

        Debug.DrawRay(_source.position, direction * _distanceThresholdmax, Color.red);
        if (Physics2D.Raycast(_source.position, direction, _distanceThresholdmax, LayerMask.GetMask("Player")) )
        {
            return true;
        }

        return false;
    }

}
