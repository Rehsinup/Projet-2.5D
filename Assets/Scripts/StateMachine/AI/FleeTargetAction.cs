using UnityEngine;

public class FleeTargetAction : StateAction
{
    Rigidbody2D _rigidbody;
    Transform _myTrasform;
    Transform _targetToFlee;
    AIMouvementValues _aiMouvementValues;
    float _followSpeedModifier = 1;
    float _followHeightModifier = 1;

    Vector2 _forceToAdd = Vector2.zero;
    Vector2 _currentHorizontalVelocity = Vector2.zero;
    Vector2 _direction = Vector2.one;

    float _fixedDeltaTime = 0;

    public FleeTargetAction(string name, Rigidbody2D rigidbody, Transform myTrasform, Transform targetToFlee, AIMouvementValues aiMouvementValues) : base(name)
    {
        _rigidbody = rigidbody;
        _myTrasform = myTrasform;
        _targetToFlee = targetToFlee;
        _aiMouvementValues = aiMouvementValues;
        _followSpeedModifier = aiMouvementValues.FolloSpeedModifier; 
        _followHeightModifier = aiMouvementValues.FolloSpeedModifier * aiMouvementValues.HeightFollowMultiplier;
    }

    public override void Init()
    {
        base.Init();
        _aiMouvementValues.animationControleur.PlayAnimation("Run");

    }

    public override void Run(float deltaTime)
    {
        base.Run(deltaTime);
    }

    public override void FixedRun(float fixedDeltaTime)
    {
        base.FixedRun(fixedDeltaTime);
        _fixedDeltaTime = fixedDeltaTime;

        _forceToAdd = Vector2.zero;

        UpdateDirection();
        Movement();
        if (_aiMouvementValues.IsFlying)
            HorizontalMovement();

        _rigidbody.linearVelocity += _forceToAdd;
    }

    private void Movement()
    {
        Vector2 maxSpeed = new Vector2(_aiMouvementValues.MaxSpeed * _followSpeedModifier * _direction.x, 0.0f);

        float velocityDot = Mathf.Clamp(Vector2.Dot(_rigidbody.linearVelocity, maxSpeed), -1.0f, 1.0f);
        velocityDot = _aiMouvementValues.AccelerationRemapFromVelocityDot.Evaluate(velocityDot);
        float acceleration = _aiMouvementValues.Acceleration * _followSpeedModifier * velocityDot * _fixedDeltaTime;

        _currentHorizontalVelocity = Vector2.MoveTowards(_currentHorizontalVelocity, maxSpeed, acceleration);

        Vector2 velocityDelta = _currentHorizontalVelocity - _rigidbody.linearVelocity;
        velocityDelta.y = 0.0f;

        velocityDelta = Vector2.ClampMagnitude(velocityDelta, _aiMouvementValues.MaxAcceleration * _followSpeedModifier);

        _forceToAdd += velocityDelta;


    }
    private void UpdateDirection()
    {
        _direction = _targetToFlee.position - _myTrasform.position;
        _direction.Normalize();

        _direction *= -1;

        Debug.DrawRay(_myTrasform.position, _direction * 2.0f, Color.blue);

        if (_targetToFlee.position.x > _myTrasform.position.x)
        {
            _myTrasform.localScale = new Vector3(Mathf.Abs(_myTrasform.localScale.x), _myTrasform.localScale.y, _myTrasform.localScale.z);
        }
        else
        {
            _myTrasform.localScale = new Vector3(-Mathf.Abs(_myTrasform.localScale.x), _myTrasform.localScale.y, _myTrasform.localScale.z);
        }
    }

    private void HorizontalMovement()
    {
        Vector2 maxSpeed = new Vector2(0.0f, _aiMouvementValues.MaxSpeed * _followHeightModifier * _direction.y);

        float velocityDot = Mathf.Clamp(Vector2.Dot(_rigidbody.linearVelocity, maxSpeed), -1.0f, 1.0f);
        velocityDot = _aiMouvementValues.AccelerationRemapFromVelocityDot.Evaluate(velocityDot);
        float acceleration = _aiMouvementValues.Acceleration * _followHeightModifier * velocityDot * _fixedDeltaTime;

        _currentHorizontalVelocity = Vector2.MoveTowards(_currentHorizontalVelocity, maxSpeed, acceleration);

        Vector2 velocityDelta = _currentHorizontalVelocity - _rigidbody.linearVelocity;
        velocityDelta.x = 0.0f;

        velocityDelta = Vector2.ClampMagnitude(velocityDelta, _aiMouvementValues.MaxAcceleration * _followHeightModifier);
        //velocityDelta.y = Mathf.Abs(velocityDelta.y);


        _forceToAdd += velocityDelta;


    }
}
