using System.Threading;
using UnityEngine;

public class PatrolAction : StateAction
{
    Vector3 _left;
    Vector3 _right;
    Rigidbody2D _rigidbody;
    AIMouvementValues _aiMouvementValues;
    Transform _transform;

    Vector2 _forceToAdd = Vector2.zero;
    Vector2 _currentHorizontalVelocity = Vector2.zero;
    Vector2 _currentVerticalVelocity = Vector2.zero;
    int _direction = 1;
    float _leftX;
    float _rightX;
    Vector2 _startPosition;

    float _fixedDeltaTime = 0;
    float _timer = 0;

    public PatrolAction(string name, Vector3 left, Vector3 right, Rigidbody2D rigidbody, AIMouvementValues aiMouvementValues, Transform transform) : base(name)
    {
        _left = left;
        _right = right;
        _rigidbody = rigidbody;
        _aiMouvementValues = aiMouvementValues;
        _transform = transform;

        _startPosition = rigidbody.position;
        _leftX = this._left.x;
        _rightX = this._right.x;

    }

    public override void Init()
    {
        base.Init();
        _aiMouvementValues.animationControleur.PlayAnimation("Run");
        _timer = 0;
    }

    public override void Run(float deltaTime)
    {
        base.Run(deltaTime);
    }

    public override void FixedRun(float fixedDeltaTime)
    {
        base.FixedRun(fixedDeltaTime);
        _fixedDeltaTime = fixedDeltaTime;
        _timer += fixedDeltaTime;

        _forceToAdd = Vector2.zero;

        PatrolCheck();
        MovementVertical();
        if (_aiMouvementValues.IsFlying)
            MovementHorizontal();

        _rigidbody.linearVelocity += _forceToAdd;
        if (!_aiMouvementValues.IsFlying)
            _rigidbody.position = new Vector2(_rigidbody.position.x, _startPosition.y);
    }

    private void PatrolCheck()
    {
        float posX = _rigidbody.position.x;

        if (posX >= _rightX && _direction > 0)
        {
            _direction = -1;
            _transform.localScale = new Vector3(-Mathf.Abs(_transform.localScale.x), _transform.localScale.y, _transform.localScale.z);
        }
        else if (posX <= _leftX && _direction < 0)
        {
            _direction = 1;
            _transform.localScale = new Vector3(Mathf.Abs(_transform.localScale.x), _transform.localScale.y, _transform.localScale.z);
        }
    }

    private void MovementVertical()
    {
        Vector2 maxSpeed = new Vector2(_aiMouvementValues.MaxSpeed * _direction, 0.0f);

        float velocityDot = Mathf.Clamp(Vector2.Dot(_rigidbody.linearVelocity, maxSpeed), -1.0f, 1.0f);
        velocityDot = _aiMouvementValues.AccelerationRemapFromVelocityDot.Evaluate(velocityDot);
        float acceleration = _aiMouvementValues.Acceleration * velocityDot * _fixedDeltaTime;

        _currentHorizontalVelocity = Vector2.MoveTowards(_currentHorizontalVelocity, maxSpeed, acceleration);

        Vector2 velocityDelta = _currentHorizontalVelocity - _rigidbody.linearVelocity;
        velocityDelta.y = 0.0f;

        velocityDelta = Vector2.ClampMagnitude(velocityDelta, _aiMouvementValues.MaxAcceleration);

        _forceToAdd += velocityDelta;
    }

    private void MovementHorizontal()
    {
        float direction = Mathf.Sin(_timer * _aiMouvementValues.SinWaveSpeed);

        Vector2 maxSpeed = new Vector2(0.0f, _aiMouvementValues.HeightAcceleration * direction);

        float velocityDot = Mathf.Clamp(Vector2.Dot(_rigidbody.linearVelocity, maxSpeed), -1.0f, 1.0f);
        velocityDot = _aiMouvementValues.AccelerationRemapFromVelocityDot.Evaluate(velocityDot);
        float acceleration = _aiMouvementValues.HeightAcceleration * velocityDot * _fixedDeltaTime;

        _currentVerticalVelocity = Vector2.MoveTowards(_currentVerticalVelocity, maxSpeed, acceleration);

        Vector2 velocityDelta = _currentVerticalVelocity - _rigidbody.linearVelocity;
        velocityDelta.x = 0.0f;

        velocityDelta = Vector2.ClampMagnitude(velocityDelta, _aiMouvementValues.MaxHeightAcceleration);

        _forceToAdd += velocityDelta;
    }
}
