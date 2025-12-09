using BehaviorDesigner.Runtime.Tasks.Unity.UnityCharacterController;
using UnityEngine;
using UnityEngine.Events;

public class FollowTargetAction : StateAction
{
    Rigidbody2D _rigidbody;
    Transform _myTrasform;
    Transform _targetToFollow;
    AIMouvementValues _aiMouvementValues;
    float _followSpeedModifier = 1;
    float _followHeightModifier = 1;


    Vector2 _forceToAdd = Vector2.zero;
    Vector2 _currentHorizontalVelocity = Vector2.zero;
    Vector2 _currentVerticalVelocity = Vector2.zero;
    Vector2 _direction = Vector2.one;

    float _fixedDeltaTime = 0;

    bool _errorGround = false;

    public FollowTargetAction(string name, Rigidbody2D rigidbody, Transform myTrasform, Transform targetToFollow, AIMouvementValues aiMouvementValues) : base(name)
    {
        _rigidbody = rigidbody;
        _myTrasform = myTrasform;
        _targetToFollow = targetToFollow;
        _aiMouvementValues = aiMouvementValues;
        _followSpeedModifier = aiMouvementValues.FolloSpeedModifier;
        _followHeightModifier = aiMouvementValues.FolloSpeedModifier * aiMouvementValues.HeightFollowMultiplier;

        if (_aiMouvementValues.GroundDetection == null)
        {
            Debug.LogWarning(rigidbody.transform.gameObject.name + " As no GroundDetection for AIGround");
            _errorGround = true;
        }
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
        this._fixedDeltaTime = fixedDeltaTime;

        _forceToAdd = Vector2.zero;

        UpdateDirection();
        Movement();
        if (_aiMouvementValues.IsFlying)
            HorizontalMovement();

        if (!_aiMouvementValues.IsFlying && !_errorGround)
            GroundDetection();

        _rigidbody.linearVelocity += _forceToAdd;
    }

    private void Movement()
    {
        Vector2 maxSpeed = new Vector2(_aiMouvementValues.MaxSpeed * _followSpeedModifier * _direction.x, 0.0f);

        float velocityDot = Mathf.Clamp(Vector2.Dot(_rigidbody.linearVelocity, maxSpeed), -1.0f, 1.0f);
        velocityDot = _aiMouvementValues.AccelerationRemapFromVelocityDot.Evaluate(velocityDot);
        float acceleration = _aiMouvementValues.Acceleration * _followSpeedModifier  * velocityDot * _fixedDeltaTime;

        _currentHorizontalVelocity = Vector2.MoveTowards(_currentHorizontalVelocity, maxSpeed, acceleration);

        Vector2 velocityDelta = _currentHorizontalVelocity - _rigidbody.linearVelocity;
        velocityDelta.y = 0.0f;

        velocityDelta = Vector2.ClampMagnitude(velocityDelta, _aiMouvementValues.MaxAcceleration * _followSpeedModifier);

        _forceToAdd += velocityDelta;
        
    }

    private void UpdateDirection()
    {
        _direction = _targetToFollow.position - _myTrasform.position;
        _direction.Normalize();

        if (_targetToFollow.position.x > _myTrasform.position.x)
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

        Vector2 maxSpeed = new Vector2(0.0f, _aiMouvementValues.MaxSpeed * _direction.y);

        float velocityDot = Mathf.Clamp(Vector2.Dot(_rigidbody.linearVelocity, maxSpeed), -1.0f, 1.0f);
        velocityDot = _aiMouvementValues.AccelerationRemapFromVelocityDot.Evaluate(velocityDot);
        float acceleration = _aiMouvementValues.Acceleration * velocityDot * _fixedDeltaTime;

        _currentVerticalVelocity = Vector2.MoveTowards(_currentVerticalVelocity, maxSpeed, acceleration);

        Vector2 velocityDelta = _currentVerticalVelocity - _rigidbody.linearVelocity;
        velocityDelta.x = 0.0f;

        velocityDelta = Vector2.ClampMagnitude(velocityDelta, _aiMouvementValues.MaxAcceleration);

        _forceToAdd += velocityDelta;
    }

    public void GroundDetection()
    {
        Vector2 size = new Vector2(0.1f, 0.1f);

        bool findground = false;
        Collider2D[] groundDetections = Physics2D.OverlapBoxAll(_aiMouvementValues.GroundDetection.position, size, 0f);
        foreach (Collider2D groundDetection in groundDetections)
        {
            if (groundDetection != null && groundDetection.transform.CompareTag("Ground"))
            {
                findground = true; 
                break;
            }
        }

        if (!findground && Mathf.Abs(_forceToAdd.x) > 0.0f)
        {
            _forceToAdd = Vector2.zero;
            _rigidbody.linearVelocity = Vector2.zero;
        }
    }

}
