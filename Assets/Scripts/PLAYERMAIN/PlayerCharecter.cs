using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerCharacter : MonoBehaviour
{


    #region --- Data Structures ---
    public enum PhysicState { Ground, Air }

    [Serializable]
    private struct MovementValues
    {
        public float MaxSpeed;
        public float Acceleration;
        public float MaxAcceleration;
        [Tooltip("Range [-1, 1]")]
        public AnimationCurve AccelerationRemapFromVelocityDot;
    }

    [Serializable]
    private struct GravityValues
    {
        public float MaxForce;
        public float Acceleration;
        public float MaxAcceleration;
        public float CoyoteTime;
        [Tooltip("Range [0, 1]")]
        public AnimationCurve GravityRemapFromCoyoteTime;
    }

    [Serializable]
    private struct JumpValues
    {
        public float ImpulseForce;
        public float Deceleration;
        public float MaxDeceleration;
        [Tooltip("Range [0, 1]")]
        public AnimationCurve DecelerationFromAirTime;
        public float Height;
        public float BufferTime;
        public float AirTimeJump;
    }
    [Serializable]
    private struct DashValues
    {
        [Header("Dash Settings")]
        public float DashSpeed;
        public float DashLength;
        public float DashCooldown;

        [Header("Behavior")]
        public bool AllowDirectionalInfluence;
        public bool CancelOnJump;
        [Range(0f, 1f)] public float MomentumRetention;

        [Header("Curve")]
        public AnimationCurve DashCurve;

        // Runtime values (hidden from Inspector)
        [HideInInspector] public bool IsDashing;
        [HideInInspector] public bool CanDash;
        [HideInInspector] public float DashTimer;
        [HideInInspector] public float DashCooldownTimer;
        [HideInInspector] public Vector2 DashDir;
    }





    [Header("Gameplay")]
    [SerializeField] private DashValues _dash = new DashValues();
    [SerializeField] private MovementValues _groundPhysic = new MovementValues();
    [SerializeField] private MovementValues _airPhysic = new MovementValues();
    [SerializeField] private GravityValues _gravityParameters = new GravityValues();
    [SerializeField] private JumpValues _jumpParameters = new JumpValues();
    [SerializeField] private ContactFilter2D _groundContactFilter = new ContactFilter2D();


    // Components
    private Rigidbody2D _rigidbody;

    #endregion

    



    public event Action<PhysicState> OnPhysicStateChanged;

    #region --- Updates unity ---
    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _horizontalPhysic = _groundPhysic;
        CalculateJumpTime();

        OnPhysicStateChanged += ChangePhysic;
        OnPhysicStateChanged += ResetGravity;
        OnPhysicStateChanged += CancelJump;
        OnPhysicStateChanged += TryJumpBuffer;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        CalculateJumpTime();
    }
#endif

    private void CalculateJumpTime()
    {
        _jumpTime = _jumpParameters.Height / _jumpParameters.ImpulseForce;
    }

    private void FixedUpdate()
    {
        _forceToAdd = Vector2.zero;

        // events
        GroundDetection();
        ManageAirTime();
        ManageCoyoteTime();
        if (_dash.IsDashing && _rigidbody.IsTouching(_groundContactFilter) && !_isGrounded)
            StopDash();

        
        ApplyDash();

        if (_dash.IsDashing)
        {
            Gravity();  
            _rigidbody.linearVelocity += _forceToAdd;
            return;         
        }

        // pysiques
        ApplyMovement();
        Gravity();
        ApplyJumpForce();


        _rigidbody.linearVelocity += _forceToAdd;
    }
    #endregion

    #region --Detections (ground air wall)--
    
    private bool _isGrounded = true;

    // Air
    private float _airTime = 0f;
    private bool _isInCoyoteTime = false;
    private void GroundDetection()
    {
        //On utilise le filtre qui contient l'inclinaison du sol pour savoir si le rigidbody touche le sol ou non
        bool isTouchingGround = _rigidbody.IsTouching(_groundContactFilter);

        //Si le rigidbody touche le sol mais on a en memoire qu'il ne le touche pas, on est sur la frame ou il touche le sol
        if (isTouchingGround && !_isGrounded)
        {
            _isGrounded = true;
            //On invoque l'event en passant true pour signifier que le joueur arrive au sol
            OnPhysicStateChanged.Invoke(PhysicState.Ground);
        }
        //Si le rigidbody ne touche pas le sol mais on a en memoire qu'il le touche, on est sur la frame ou il quitte le sol
        else if (!isTouchingGround && _isGrounded)
        {
            _isGrounded = false;
            if (!_isJumping)
                _isInCoyoteTime = true;
            //On invoque l'event en passant false pour signifier que le joueur quitte au sol
            OnPhysicStateChanged.Invoke(PhysicState.Air);
        }
    }
    private void ManageAirTime()
    {
        if (!_isGrounded)
            _airTime += Time.fixedDeltaTime;
    }

    private void ManageCoyoteTime()
    {
        if (_airTime > _gravityParameters.CoyoteTime)
            _isInCoyoteTime = false;
    }

    private void ChangePhysic(PhysicState groundState)
    {
        if (groundState == PhysicState.Ground)
            _horizontalPhysic = _groundPhysic;
        else if (groundState == PhysicState.Air)
            _horizontalPhysic = _airPhysic;
    }
    #endregion

    #region --mouvement --
     // Horizontal movement
    private float _currentHorizontalVelocity = 0f;
    private float _movementInput;

    private MovementValues _horizontalPhysic;
    private Vector2 _forceToAdd = Vector2.zero;

    private void ApplyMovement()
    {
        float maxSpeed = _horizontalPhysic.MaxSpeed * _movementInput;
        float velocityDot = Mathf.Clamp(_rigidbody.linearVelocityX * maxSpeed, -1.0f, 1.0f);
        velocityDot = _horizontalPhysic.AccelerationRemapFromVelocityDot.Evaluate(velocityDot);
        float acceleration = _horizontalPhysic.Acceleration * velocityDot * Time.fixedDeltaTime;

        //On fait avancer notre vitesse actuelle vers la max speed en fonction de l'acceleration
        _currentHorizontalVelocity = Mathf.MoveTowards(_currentHorizontalVelocity, maxSpeed, acceleration);

        //On calcul l'�cart entre la velocit� actuelle du rigidbody et la v�locit� cible
        float velocityDelta = _currentHorizontalVelocity - _rigidbody.linearVelocityX;

        //On clamp le delta de v�locit� avec l'acceleration maximum en n�gatif et positif pour �viter des bugs dans la physic
        velocityDelta = Mathf.Clamp(velocityDelta, -_horizontalPhysic.MaxAcceleration, _horizontalPhysic.MaxAcceleration);

        //On a ajoute le delta de v�locit� � la force � donn� ce tour de boucle au rigidbody
        _forceToAdd.x += velocityDelta;
    }

    public void GetMovementInput(Vector2 input)
    {
        _movementInput = input.x;
    }

    #endregion
    #region --gravity--

    private float _currentGravity = 0f;
    private float _gravityDirection = 1f;

    private void Gravity()
    {
        if (_isGrounded || _isJumping || _dash.IsDashing)
            return;


        float coyoteTimeRatio = Mathf.Clamp01(_airTime / _gravityParameters.CoyoteTime);
        float coyoteTimeFactor = _isInCoyoteTime ? _gravityParameters.GravityRemapFromCoyoteTime.Evaluate(coyoteTimeRatio) : 1.0f;
        float acceleration = _gravityParameters.Acceleration * coyoteTimeFactor * Time.fixedDeltaTime;

        _currentGravity = Mathf.MoveTowards(_currentGravity, _gravityParameters.MaxForce, acceleration);

        float velocityDelta = _currentGravity - _rigidbody.linearVelocity.y;
        velocityDelta = Mathf.Clamp(velocityDelta, -_gravityParameters.MaxAcceleration, 0.0f);

        _forceToAdd.y += velocityDelta * _gravityDirection;
    }

    private void ResetGravity(PhysicState state)
    {
        if (state != PhysicState.Air)
        {
            _currentGravity = 0f;
            _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, 0f);
            _airTime = 0f;
        }
    }





   
    

    #region --jump-- 

    //variables

    private float _currentJumpForce = 0f;
    private bool _isJumping = false;
    private float _jumpTime = 0f;
    private float _startJumpTime = 0f;
    private bool _bufferJump = false;

 

    public void StartJump()
    {
        if ((!_isGrounded && !_isInCoyoteTime) || _isJumping)
        {
            _bufferJump = true;
            Invoke(nameof(StopJumpBuffer), _jumpParameters.BufferTime);
            return;
        }

        _currentJumpForce = _jumpParameters.ImpulseForce;
        _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, _currentJumpForce);
        _isJumping = true;
        _isInCoyoteTime = false;
        _startJumpTime = _airTime;
    }

    private void StopJumpBuffer()
    {
        _bufferJump = false;
    }

    private void CancelJump(PhysicState state)
    {
        if (state != PhysicState.Air)
        {
            _isJumping = false;
            _currentJumpForce = 0f;
        }
    }

    private void TryJumpBuffer(PhysicState state)
    {
        if (state != PhysicState.Air && _bufferJump)
        {
            StartJump();
            _bufferJump = false;
            CancelInvoke(nameof(StopJumpBuffer));
        }
    }

    private void ApplyJumpForce()
    {
        if (!_isJumping) return;

        float jumpTimeRatio = Mathf.Clamp01((_airTime - _startJumpTime) / _jumpTime);
        float deceleration = _jumpParameters.Deceleration * _jumpParameters.DecelerationFromAirTime.Evaluate(jumpTimeRatio) * Time.fixedDeltaTime;

        _currentJumpForce = Mathf.MoveTowards(_currentJumpForce, 0f, deceleration);

        float velocityDelta = _currentJumpForce - _rigidbody.linearVelocity.y;
        velocityDelta = Mathf.Clamp(velocityDelta, -_jumpParameters.MaxDeceleration, _jumpParameters.MaxDeceleration);

        _forceToAdd.y += velocityDelta;

        if (jumpTimeRatio >= 1f)
        {
            _isJumping = false;
            _currentJumpForce = 0f;
        }
    }
    #endregion


    #region --Dash--

    public void Dash()
{
    if (!_dash.CanDash || _dash.IsDashing) return;

    float dashDirX = (_movementInput != 0f)
        ? Mathf.Sign(_movementInput)
        : Mathf.Sign(transform.localScale.x);

    _dash.DashDir = new Vector2(dashDirX, 0f);
    _dash.IsDashing = true;
    _dash.CanDash = false;
    _dash.DashTimer = 0f;
    _isJumping = false;
}

    private void ApplyDash()
    {
        // Handle cooldown timer
        if (!_dash.CanDash)
        {
            _dash.DashCooldownTimer += Time.fixedDeltaTime;
            if (_dash.DashCooldownTimer >= _dash.DashCooldown)
            {
                _dash.CanDash = true;
                _dash.DashCooldownTimer = 0f;
            }
        }

        // Skip if not dashing
        if (!_dash.IsDashing) return;

        // Dash duration and curve
        _dash.DashTimer += Time.fixedDeltaTime;
        float dashDuration = _dash.DashLength / _dash.DashSpeed;
        float t = Mathf.Clamp01(_dash.DashTimer / dashDuration);
        float curve = _dash.DashCurve.Evaluate(t);

        // Dash velocity
        Vector2 dashVel = _dash.DashDir * _dash.DashSpeed * curve;

        // Optional directional influence
        if (_dash.AllowDirectionalInfluence && Mathf.Abs(_movementInput) > 0.1f)
            dashVel.x = Mathf.Lerp(dashVel.x, _movementInput * _dash.DashSpeed, 0.2f);

        _rigidbody.linearVelocity = dashVel;
        _rigidbody.linearVelocity = new Vector2(dashVel.x, _rigidbody.linearVelocity.y);

        // Cancel if jumping
        if (_dash.CancelOnJump && _isJumping)
        {
            _dash.IsDashing = false;
            return;
        }

        // End dash after duration
        if (_dash.DashTimer >= dashDuration)
        {
            _dash.IsDashing = false;
            _rigidbody.linearVelocity = _dash.DashDir * _dash.DashSpeed * _dash.MomentumRetention;
        }
    }
    private void StopDash()
    {
        _dash.IsDashing = false;

        // Give final retained momentum
        _rigidbody.linearVelocity = new Vector2(
            _dash.DashDir.x * _dash.DashSpeed * _dash.MomentumRetention,
            _rigidbody.linearVelocity.y
        );
    }

    #endregion









    
    #endregion

    #region --- Combat & Interaction ---
    public void Attack_Heavy() => Debug.Log("[PlayerCharacter] Heavy attack performed!");
    public void Attack_Light() => Debug.Log("[PlayerCharacter] Light attack performed!");
    public void Interact() => Debug.Log("[PlayerCharacter] Interact triggered!");
    #endregion

    #region --- System / Utility ---
    public void Pause() => Debug.Log("[PlayerCharacter] Game paused!");
    #endregion
}
