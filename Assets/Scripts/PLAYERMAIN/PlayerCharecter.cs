using System;
using BehaviorDesigner.Runtime.Tasks.Unity.UnityCharacterController;
using UnityEngine;
using UnityEngine.Events;



//a faire
// smooth knockback  , timer , mort du perso 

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
        public float attackFloatTime;


    }

    [Serializable]
    private struct JumpValues
    {
        public float ImpulseForce;
        public int Airjumps;
        public float Deceleration;
        public float MaxDeceleration;
        public float jumpCancelMultiplier;
        public bool CanAirJump;
        public bool CanCancelJump;

        [Tooltip("Range [0, 1]")]
        public AnimationCurve DecelerationFromAirTime;
        public float Height;
        public float BufferTime;

        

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
        public bool dashresetsattack;
        [UnityEngine.Range(0f, 1f)] public float MomentumRetention;

        [Header("Curve")]
        public AnimationCurve DashCurve;

        // Runtime values (hidden from Inspector)
        [HideInInspector] public bool IsDashing;
        [HideInInspector] public bool CanDash;
        [HideInInspector] public float DashTimer;
        [HideInInspector] public float DashCooldownTimer;
        [HideInInspector] public Vector2 DashDir;

        public DashValues(float defaultValue = 0.0f)
        {
            DashSpeed = 20f;
            DashLength = 2f;
            DashCooldown = 1f;
            AllowDirectionalInfluence = true;
            CancelOnJump = true;
            dashresetsattack = false;
            MomentumRetention = 0.5f;
            DashCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);

            IsDashing = false;
            CanDash = true;
            DashTimer = 0f;
            DashCooldownTimer = 0f;
            DashDir = Vector2.zero;
        }
    }

    [Serializable]
private struct AttackValues
{
    // ================================================
    // 1. CORE ATTACK PARAMETERS
    // ================================================
    [Header("Attack")]
    

    public float stuntime;              // How long the opponent is stunned
    public float damage;                // Damage dealt
    public Vector2 placement;
    public Vector2 size;                // Hitbox size
    public bool viewhitbox;
    public Vector2 knockbackpower;      // Force applied to enemy


    // ================================================
    // 2. COMBO SYSTEM
    // ================================================
    [Header("Combo")]
    public int combo_amount;            // How many attacks in the chain
    public float TimeBetweenAtk;          // Time allowed to input next attack early
    [HideInInspector] public float AttackCooldown;        // Time between attacks
    public float AfterComboCooldown;      // Time after finishing a full combo


    // ================================================
    // 3. ATTACK DASH / MOVEMENT BOOSTS
    // ================================================
    [Header("Attack ")]
    public float AttackBoostImpulse;       // Dash speed during attack
    public float AttackBoostDistance;
    public float waitingTime;  
    public float attackDuration;      // How long the dash lasts
    public float groundboost;           // Boost when attacking on ground
    public float inairboost;            // Boost when attacking in air


   
    // --- Attack State ---
    [HideInInspector] public bool IsAttacking;
    [HideInInspector] public float AttackCooldownTimer;
    [HideInInspector] public float currentTimeBetweenAtk;

    // --- Combo State ---
    [HideInInspector] public float comboCooldown;
    [HideInInspector] public int currentcombo;

    // --- Dash State ---
    [HideInInspector] public bool AttackOnCooldown;
    [HideInInspector] public float AttackTimer;
    [HideInInspector] public float Attackcurrentcooldown;
    [HideInInspector] public Vector2 AttackDashDir;

    public AttackValues(float defaultValue = 0.0f)
        {
            stuntime = 1.0f;              // How long the opponent is stunned
            damage = 5.0f;                // Damage dealt
            placement= new Vector2(0,0);
            size= new Vector2(2,2);                // Hitbox size
            viewhitbox= false;
            knockbackpower= new Vector2();      // Force applied to enemy


            // ================================================
            // 2. COMBO SYSTEM
            // ================================================
            combo_amount= 3;            // How many attacks in the chain
            TimeBetweenAtk= 0.5f;          // Time allowed to input next attack early
            AttackCooldown= 0.0f;        // Time between attacks
            AfterComboCooldown= 1.2f;      // Time after finishing a full combo


            // ================================================
            // 3. ATTACK DASH / MOVEMENT BOOSTS
            // ================================================
            AttackBoostImpulse= 20.0f;       // Dash speed during attack
            AttackBoostDistance= 1.85f;
            waitingTime= 0.1f;  
            attackDuration= 0.8f;      // How long the dash lasts
            groundboost= 0.0f;           // Boost when attacking on ground
            inairboost= 0.0f;            // Boost when attacking in air


        
            // --- Attack State ---
            IsAttacking= false;
            AttackCooldownTimer= 0.0f;
            currentTimeBetweenAtk= 0.0f;

            // --- Combo State ---
            comboCooldown= 0.0f;
            currentcombo= 0;

            // --- Dash State ---
            AttackOnCooldown= false;
            AttackTimer= 0.0f;
            Attackcurrentcooldown= 0.0f;
            AttackDashDir= new Vector2();
            
        }
    }


    [Serializable]
    private struct knockback
    {
        [Header("smoothing")] 
        public float knockbacktime;
        public float reducer;


        [Header("default")] 
        public float BaseHoriKnock;
        public float BaseVertKnock ;

        public knockback(float def = 0.0f)
        {
            knockbacktime = 0.3f;
            reducer = 0.1f;
            BaseHoriKnock = 3.0f;
            BaseVertKnock = 0.3f;
        }
    }

    private enum State { Idle, Move, Heavy, Light, Up, Dash, Jump, Fall ,Death, Knockback};
    private State currentState = State.Idle;

    [Serializable]

    private struct invoke
    {
        [Serializable]
        public struct Lightcombo
        {
            public UnityEvent Light_atk1;
            public UnityEvent Light_atk2;
            public UnityEvent Light_atk3;

        }
       
        
        [Serializable]
        public struct Heavycombo
        {
            public UnityEvent Heavy_atk1;
            public UnityEvent Heavy_atk2;
            public UnityEvent Heavy_atk3;

        }
        
        [Serializable]

        public struct Upatks
        {
            public UnityEvent Up_atk;
            public UnityEvent UpAir_atk1;
            public UnityEvent UpAir_atk2;
        }
        
        public Lightcombo LightATK;

        public Upatks UPattack;
        public Heavycombo HeavyAtk;

        public UnityEvent OnStartJump;
        public UnityEvent StoppedRunning;
        public UnityEvent IsRunning;
    
        public UnityEvent Death;
        public UnityEvent HitSelf;
        public UnityEvent Idle;
        public UnityEvent Dash;
        public UnityEvent Fall;
        
    }
    [SerializeField] private invoke evenement;




    [Header("Gameplay")]

    [SerializeField] private AttackValues _LightAttack = new AttackValues(0.0f);
    [SerializeField] private AttackValues _HeavyAttack = new AttackValues(0.0f);
    [SerializeField] private AttackValues _UpAttack = new AttackValues(0.0f);
    [SerializeField] private DashValues _dash = new DashValues();
    [SerializeField] private MovementValues _groundPhysic = new MovementValues();
    [SerializeField] private MovementValues _airPhysic = new MovementValues();
    [SerializeField] private GravityValues _gravityParameters = new GravityValues();
    [SerializeField] private JumpValues _jumpParameters = new JumpValues();
    [SerializeField] private ContactFilter2D _groundContactFilter = new ContactFilter2D();
    [SerializeField] private ContactFilter2D _ceilingContactFilter = new ContactFilter2D();
    [SerializeField] private ContactFilter2D _leftWallFilter = new ContactFilter2D();
    [SerializeField] private ContactFilter2D _rightWallFilter = new ContactFilter2D();

    [SerializeField] private knockback _knockback = new knockback(1f);


    [Header("secondary variables")]
    [SerializeField] private float maxAirAttacks = 0;
    [SerializeField] private float maxAirDash = 0;
    [SerializeField] private bool _romeoDebug = false;


    // Components
    [SerializeField] private AnimationControleur animationControleur;
    private Rigidbody2D _rigidbody;
    private CapsuleCollider2D _collider;
    public bool _isforground = true;  
    private bool _IsAttacking = false;
    private float airAttacks = 0;
    private float Airdash = 0;
    private AttackValues _currentAttack;
    private float _moveupcheck = 0.0f;

    private float afterattackfloat = 0.0f;
    private Vector2 _knockbackpower = new Vector2(0.0f,0.0f);

    
    

    private Vector2 _prePhysicPosition = Vector2.zero;
    private bool IsTouchingWall =>
    _rigidbody.IsTouching(_leftWallFilter) || _rigidbody.IsTouching(_rightWallFilter);

    [SerializeField] public Transform attackpoint;
    RequireComponent Health;


    
    

    //Debug 
    [SerializeField] GameObject debughitbox;

 
    private bool _DeathLock;
    private Vector2 _capsulesizey = new Vector2(1.0f,1.0f);

    private bool _IsRunning = false;

    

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


    private void Start()
    {
        CapsuleCollider2D _collider = GetComponent<CapsuleCollider2D>();
        _capsulesizey = new Vector2(_collider.size.y , _collider.offset.y);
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
        _prePhysicPosition = _rigidbody.position;

        // events
        GroundDetection();
        ManageAirTime();
        ManageCoyoteTime();

        //animations
        if (_movementInput < 0 &&  _rigidbody.linearVelocity.x < 0 )
        {
            transform.localScale = new Vector3(-1,transform.localScale.y,1);
        }
        else if (_movementInput > 0 &&  _rigidbody.linearVelocity.x > 0 )
        {
            transform.localScale = new Vector3(1,transform.localScale.y,1);
            
        }


        // pysiques
        ApplyDash();

        ApplyJumpForce();
        ApplyMovement();
        Applyknockback();
        ApplyAttack();
        if (_currentAttack.AttackOnCooldown) 
            UpdateAttackCooldown();

        //attack cooldown reset

        Attackreset();


        Gravity();
        RestartGravity();




        if (_dash.IsDashing && _rigidbody.IsTouching(_groundContactFilter) && !_isGrounded)
            StopDash();

        _rigidbody.linearVelocity += _forceToAdd;
    }

    private void LateUpdate()
    {
        //if (IsTouchingWall && velocityX != 0 && _isJumping && !_isGrounded) CancelJumpenum();
        //velocityX = _rigidbody.linearVelocityX;
        if (_prePhysicPosition == _rigidbody.position && _forceToAdd != Vector2.zero)
        {
            

            //_rigidbody.linearVelocity = new Vector2(0.0f, _rigidbody.linearVelocity.y);
            //_currentHorizontalVelocity = 0.0f;

        }

        
        



    }


    #endregion


    #region --state animations---

    private void SetState(State newState)
    {
        if (currentState == newState) return; // prevents animation flicker
        currentState = newState;
        UpdateAnimation();
    }


private void UpdateAnimation()
{
    CapsuleCollider2D _collider = GetComponent<CapsuleCollider2D>();
    if (currentState == State.Move) _IsRunning = true;
    else evenement.StoppedRunning.Invoke();



    //Debug.Log(currentState);

    switch (currentState)
    
    {
        
        case State.Idle:
            evenement.Idle.Invoke();
            recheck();

            break;
        case State.Move:
            evenement.IsRunning.Invoke();


            break;
        case State.Dash:
            evenement.Dash.Invoke();
            recheck();
            break;
        case State.Jump:
            evenement.OnStartJump.Invoke();
            _collider.size = new Vector2(_collider.size.x,0.5f);
            _collider.offset = new Vector2(_collider.offset.x,0.75f);
            break;
        case State.Fall:
            evenement.Fall.Invoke();
            recheck();

            break;
        case State.Death:
            evenement.Death.Invoke();
            _DeathLock = true;
            break;
        case State.Heavy:
            if (!_isGrounded) 
            {if (_HeavyAttack.currentcombo ==1)evenement.UPattack.UpAir_atk2.Invoke();
                if (_HeavyAttack.currentcombo ==2)evenement.UPattack.UpAir_atk2.Invoke();  
                if (_HeavyAttack.currentcombo ==3)evenement.UPattack.UpAir_atk2.Invoke(); 
                
                return;
            }
            
            if(_HeavyAttack.currentcombo ==1)evenement.HeavyAtk.Heavy_atk1.Invoke();
            else if(_HeavyAttack.currentcombo ==2)evenement.HeavyAtk.Heavy_atk2.Invoke();
            else if(_HeavyAttack.currentcombo ==3)evenement.HeavyAtk.Heavy_atk3.Invoke();

            break;
        case State.Light:
            if (!_isGrounded) 
                {if (_LightAttack.currentcombo ==1)evenement.UPattack.UpAir_atk2.Invoke();
                if (_LightAttack.currentcombo ==2)evenement.UPattack.UpAir_atk2.Invoke();  
                if (_LightAttack.currentcombo ==3)evenement.UPattack.UpAir_atk2.Invoke();  
                    
                    return;
                }
            if (_LightAttack.currentcombo ==1)evenement.LightATK.Light_atk1.Invoke();
            if (_LightAttack.currentcombo ==2)evenement.LightATK.Light_atk2.Invoke();
            if (_LightAttack.currentcombo ==3)evenement.LightATK.Light_atk3.Invoke();


            break;
        case State.Up:
        
            if (!_isGrounded) 

            
            {if (_UpAttack.currentcombo ==1)evenement.UPattack.UpAir_atk1.Invoke();
             if (_UpAttack.currentcombo ==2)evenement.UPattack.UpAir_atk2.Invoke();
             Debug.Log(_UpAttack.currentcombo);
                return;
            }
            evenement.UPattack.Up_atk.Invoke();

            break;
        
    }
}


    private void recheck()
    {   
        CapsuleCollider2D _collider = GetComponent<CapsuleCollider2D>();
        _collider.size = new Vector2(_collider.size.x, _capsulesizey.x);
            _collider.offset = new Vector2(_collider.offset.x,  _capsulesizey.y);
        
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
            if (_isJumping == true) return;
            _isGrounded = true;
            //On invoque l'event en passant true pour signifier que le joueur arrive au sol
            OnPhysicStateChanged.Invoke(PhysicState.Ground);
        }
        //Si le rigidbody ne touche pas le sol mais on a en memoire qu'il le touche, on est sur la frame ou il quitte le sol
        else if (!isTouchingGround && _isGrounded)
        {
            
            _isGrounded = false;
            if (!_isJumping && !_dash.IsDashing && !_IsAttacking)
                _isInCoyoteTime = true;
            //On invoque l'event en passant false pour signifier que le joueur quitte au sol
            OnPhysicStateChanged.Invoke(PhysicState.Air);
        }
        if (_isGrounded && !_IsAttacking)
        {
            airAttacks = 0;
            Airdash = 0;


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
    private int _movementInput;

    private MovementValues _horizontalPhysic;
    private Vector2 _forceToAdd = Vector2.zero;

    private void ApplyMovement()
    {
        if (_DeathLock) return;

        if (( _IsAttacking&& !_UpAttack.IsAttacking) || _dash.IsDashing ) return ;

        if ( IsTouchingWall && Mathf.Abs(_movementInput) > 0.1f)
        {

            if ( _rigidbody.IsTouching(_leftWallFilter) && ( _movementInput <0 ))
            {
 
                if (_isGrounded && !_isJumping) SetState(State.Idle);
                //_IsRunning = false;
                
  
                _movementInput = 0;                 
                
            }

            if (_rigidbody.IsTouching(_rightWallFilter) && ( _movementInput >0 ))
            {
                _movementInput = 0; 
                if (_isGrounded && !_isJumping) SetState(State.Idle);
                //_IsRunning = false;
                

            }

            
        }
        if (_isGrounded &&_movementInput !=0) SetState(State.Move);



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
        if (_UpAttack.IsAttacking) _forceToAdd.x = _forceToAdd.x *0.5f ;
    }

    public void GetMovementInput(Vector2 input)
    {
        if (_DeathLock) return;
        if (_IsAttacking&& !_UpAttack.IsAttacking || knockduration > 0)
        {
            _movementInput = 0;
           return; 
        }
         
        
        if (input.x == 0 && currentState == State.Move) // && !_dash.IsDashing && !_isJumping && _isGrounded) 
        {SetState(State.Idle);
        }
        if (input.x >0) _movementInput = 1  ;
        else if (input.x < 0) _movementInput = -1;
        else _movementInput =0;
        _moveupcheck = input.y;
    }


    public void ResetMouvement()
    {
        _rigidbody.linearVelocity = new Vector2(0.0f, _rigidbody.linearVelocity.y);
        _currentHorizontalVelocity = 0.0f;
        _forceToAdd = Vector2.zero;

    }

    #endregion
    #region --gravity--

    private float _currentGravity = 0f;
    private float _gravityDirection = 1f;

    private void Gravity()
    {
        
        if (_isGrounded || _isJumping || _dash.IsDashing || _IsAttacking  ||  recievingknockback)
            return;

        //_IsRunning = false;
        if (afterattackfloat > 0 &&(_HeavyAttack.combo_amount >_HeavyAttack.currentcombo ||_LightAttack.combo_amount > _LightAttack.currentcombo) ) 
        {
            afterattackfloat -= Time.fixedDeltaTime;
            return;
        }




        float coyoteTimeRatio = Mathf.Clamp01(_airTime / _gravityParameters.CoyoteTime);
        float coyoteTimeFactor = _isInCoyoteTime ? _gravityParameters.GravityRemapFromCoyoteTime.Evaluate(coyoteTimeRatio) : 1.0f;
        float acceleration = _gravityParameters.Acceleration * coyoteTimeFactor * Time.fixedDeltaTime;

        _currentGravity = Mathf.MoveTowards(_currentGravity, _gravityParameters.MaxForce, acceleration);

        float velocityDelta = _currentGravity - _rigidbody.linearVelocity.y;
        velocityDelta = Mathf.Clamp(velocityDelta, -_gravityParameters.MaxAcceleration, 0.0f);

        _forceToAdd.y += velocityDelta * _gravityDirection;
        if (_DeathLock) return;
        if (currentState != State.Knockback)
        SetState(State.Fall);
    }

    private void ResetGravity(PhysicState state)
    {
        if (state != PhysicState.Air && !_isJumping)
        {
            _currentGravity = 0f;
            _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, 0f);
            _airTime = 0f;
            _isJumping = false;
            _isCancelingJump = false;
            _currentJumpForce = 0f;
            _startJumpTime = 0f;
        }
    }
    private void ResetGrav()
    {
        if (_isJumping) return;
        _currentGravity = 0f;
        _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, 0f);
        _airTime = 0f;
    }

    private void RestartGravity()
    {
        
        bool shouldFreeze = 
            ((_IsAttacking && airAttacks < maxAirAttacks) && !_UpAttack.IsAttacking)
            || _dash.IsDashing ;

        if (shouldFreeze && !_isGrounded)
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
    private bool _isCancelingJump = false;




    public void StartJump()
    {
        if (_DeathLock) return;
        if (_dash.IsDashing) return;
        if ((!_isGrounded && !_isInCoyoteTime) || _isJumping)
        {
            _bufferJump = true;
            Invoke(nameof(StopJumpBuffer), _jumpParameters.BufferTime);
            return;
        }
        _currentJumpForce = _jumpParameters.ImpulseForce;
        _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, _currentJumpForce);
        _isJumping = true;
        if (_isGrounded) _UpAttack.currentcombo = 0;
        _dash.IsDashing = false;
        _isInCoyoteTime = false;
        _startJumpTime = _airTime;

        SetState(State.Jump);
        


    }

    private void StopJumpBuffer()
    {
        _bufferJump = false;
    }

    private void CancelJump(PhysicState state)
    {
        if (_DeathLock) return;
        if (state != PhysicState.Air)
        {
            _isJumping = false;
            _currentJumpForce = 0f;
            SetState(State.Idle);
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
        if (_DeathLock) return;
        if (!_isJumping) return;
        if (_rigidbody.IsTouching(_ceilingContactFilter))
        {
            _isJumping = false;
            _isCancelingJump = false;
            _currentJumpForce = 0f;
            return;
        }
        //_IsRunning = false;
        float jumpTimeRatio = Mathf.Clamp01((_airTime - _startJumpTime) / _jumpTime);


        float baseDeceleration = _jumpParameters.Deceleration * _jumpParameters.DecelerationFromAirTime.Evaluate(jumpTimeRatio);


        if (_isCancelingJump)
            baseDeceleration *= _jumpParameters.jumpCancelMultiplier;

        float deceleration = baseDeceleration * Time.fixedDeltaTime;

        _currentJumpForce = Mathf.MoveTowards(_currentJumpForce, 0f, deceleration);

        float velocityDelta = _currentJumpForce - _rigidbody.linearVelocity.y;
        velocityDelta = Mathf.Clamp(velocityDelta, -_jumpParameters.MaxDeceleration, _jumpParameters.MaxDeceleration);

        _forceToAdd.y += velocityDelta;

        if (jumpTimeRatio >= 1f || _currentJumpForce <= 0f)
        {
            _isJumping = false;
            _isCancelingJump = false;
            _currentJumpForce = 0f;
            SetState(State.Fall);
        }
    }
    
    public void CancelJumpenum()
    {
        if (_DeathLock) return;
        if (_isJumping && !_dash.IsDashing )
        {
            _isCancelingJump = true;
        }

    }

    

    #endregion


    #region --Dash--

    public void Dash()
    {
        if (_DeathLock) return;
        if (!_dash.CanDash || _dash.IsDashing || Airdash >= maxAirDash) return;


        float dashDirX = (_movementInput != 0f)
            ? Mathf.Sign(_movementInput)
            : Mathf.Sign(transform.localScale.x);
        SetState(State.Dash);

        _dash.DashDir = new Vector2(dashDirX, 0f);
        _dash.IsDashing = true;
        _dash.CanDash = false;
        _dash.DashTimer = 0f;
        _isJumping = false;
        
        
        _currentJumpForce = 0f;
        _isInCoyoteTime = false;
        if (_IsAttacking) EndAttack();
        ResetMouvement();
        AirChecks();
        Health hp = GetComponent<Health>();
        hp.gainImmunity();
        

        if (_dash.dashresetsattack) airAttacks = 0;
    }

    private void ApplyDash()
    {
        if (_DeathLock) return;
        if (!_dash.CanDash)
        {
            _dash.DashCooldownTimer += Time.fixedDeltaTime;
            if (_dash.DashCooldownTimer >= _dash.DashCooldown)
            {
                _dash.CanDash = true;
                _dash.DashCooldownTimer = 0f;
            }
        }


        if (!_dash.IsDashing) return;


        _dash.DashTimer += Time.fixedDeltaTime;
        float dashDuration = _dash.DashLength / _dash.DashSpeed;
        float t = Mathf.Clamp01(_dash.DashTimer / dashDuration);
        float curve = _dash.DashCurve.Evaluate(t);


        Vector2 dashVel = _dash.DashDir * _dash.DashSpeed * curve;


        if (_dash.AllowDirectionalInfluence && _dash.DashTimer < 0.1f)
        {
            if (Mathf.Abs(_movementInput) > 0.1f)
                _dash.DashDir = new Vector2(Mathf.Sign(_movementInput), 0f);
        }
        _rigidbody.linearVelocity = dashVel;
        _rigidbody.linearVelocity = new Vector2(dashVel.x, _rigidbody.linearVelocity.y);


        if (_dash.CancelOnJump && _isJumping)
        {
            _dash.IsDashing = false;
            return;
        }

        // End dash after duration
        if (_dash.DashTimer >= dashDuration)
        {
            _dash.IsDashing = false;
            if (!_isGrounded) SetState(State.Fall);
            else SetState(State.Move);
            Health hp = GetComponent<Health>();
            hp.loseImmunity();
            _rigidbody.linearVelocity = _dash.DashDir * _dash.DashSpeed * _dash.MomentumRetention;
            ResetGrav();
            if (!_isGrounded) _isJumping = true;
        }
    }
    private void StopDash()
    {
        _dash.IsDashing = false;

        // Give final retained momentum
        ResetGrav();
        if (!_isGrounded) _isJumping = true;
        _rigidbody.linearVelocity = new Vector2(
            _dash.DashDir.x * _dash.DashSpeed * _dash.MomentumRetention,
            0.0f
            
        );
        

    }

    #endregion


   






    #endregion


    #region  ---attack start---

    // ───────────────────────────────────
    // PUBLIC ATTACK ENTRY POINTS
    // ───────────────────────────────────

public void Attack_Light()
{
    if (_DeathLock) return;

    if (_IsAttacking) return;
    if (_LightAttack.combo_amount > 0 && _LightAttack.currentcombo >= _LightAttack.combo_amount)
    {
        if (_romeoDebug)
            Debug.Log("Light attack combo max reached");
        return;
    }
    
    _LightAttack.currentcombo +=1;
    _LightAttack.currentTimeBetweenAtk = _LightAttack.TimeBetweenAtk;
    _HeavyAttack.comboCooldown = 0;
    if (_LightAttack.currentcombo ==  _LightAttack.combo_amount)
        _LightAttack.comboCooldown = _LightAttack.AfterComboCooldown;
    SetState(State.Idle);
    SetState(State.Light);
    TryPerformAttack(_LightAttack, "Light attack performed");
}



public void Attack_Heavy()
{
    if (_DeathLock) return;
    if (_moveupcheck >0 ) 
    { 
        
        if (_IsAttacking) return;
        //if (HasUpedattacked== true) 
        //{
        //}
        //HasUpedattacked = true;
        
        if (_isGrounded) _UpAttack.currentcombo = 0;

            if (_UpAttack.currentcombo >= _UpAttack.combo_amount)
            {
                if (_romeoDebug)
                    Debug.Log("heavy attack failed");
                return;
            }
        _UpAttack.IsAttacking = true;
        if (!_isGrounded) _UpAttack.currentcombo +=1;
            _UpAttack.currentTimeBetweenAtk = _UpAttack.TimeBetweenAtk;
        if (_UpAttack.currentcombo == _UpAttack.combo_amount)
        
        _UpAttack.comboCooldown = _UpAttack.AfterComboCooldown;
        SetState(State.Idle);
        SetState(State.Up);
        if (!_isGrounded) TryPerformAttack(_HeavyAttack,  "cross attack performed"); 
        else TryPerformAttack(_UpAttack,  "cross attack performed"); 
        _LightAttack.comboCooldown = 0;
        _HeavyAttack.comboCooldown = 0;
        return;
    }
    if (_IsAttacking) return;

    if (_HeavyAttack.combo_amount > 0 && _HeavyAttack.currentcombo >= _HeavyAttack.combo_amount)
    {
        if (_romeoDebug)
            Debug.Log("heavy attack failed");
        return;
    }

    _HeavyAttack.currentcombo +=1;
    _HeavyAttack.currentTimeBetweenAtk = _HeavyAttack.TimeBetweenAtk;
    _LightAttack.comboCooldown = 0;
    if (_HeavyAttack.currentcombo == _HeavyAttack.combo_amount)
        _HeavyAttack.comboCooldown = _HeavyAttack.AfterComboCooldown;
    SetState(State.Idle);
    SetState(State.Heavy);
    TryPerformAttack(_HeavyAttack, "Heavy attack performed");

    
}






// ───────────────────────────────────
// GENERIC ATTACK STARTER
// ───────────────────────────────────


#endregion 



#region  ---region---
private void TryPerformAttack(AttackValues attack,  string debugMsg)
{
    if (_DeathLock) return;

    
   

    if (airAttacks >= maxAirAttacks) return;
    // Set the current attack as a reference (class) so timers/flags persist
    if (!_isGrounded) airAttacks +=1;
    else airAttacks =0;
    _currentAttack = attack;
    attack.currentcombo += 1;


    _isJumping = false;
    if (attack.inairboost != _UpAttack.inairboost)
    {
        ResetMouvement();
    }
    StartShortDash();
    ResetGrav();




    if (_romeoDebug)
        Debug.Log(debugMsg);
    
}

// ───────────────────────────────────
// START SHORT DASH
// ───────────────────────────────────

private GameObject debugattack;

private void StartShortDash()
{
    float dir = (_movementInput != 0f)
        ? Mathf.Sign(_movementInput)
        : Mathf.Sign(transform.localScale.x);

    _currentAttack.AttackDashDir = new Vector2(dir, 0f);

    _IsAttacking = true;

    _currentAttack.IsAttacking = true;
    _currentAttack.AttackTimer = _currentAttack.attackDuration;
    _currentAttack.AttackCooldownTimer = _currentAttack.AttackCooldown;

    Destroy(debugattack);
    debugattack = Instantiate(debughitbox, attackpoint.position+ new Vector3(transform.localScale.x*_currentAttack.placement.x,_currentAttack.placement.y ,0), Quaternion.identity);
    debugattack.transform.parent = attackpoint;
    

    AirChecks();
}

// ───────────────────────────────────
// APPLY SHORT DASH (call inside FixedUpdate)
// ───────────────────────────────────

#endregion
#region  apply attack
private void ApplyAttack()
{
    if (_DeathLock) return;
    // Safety: ensure we have a current attack reference


    if (!_IsAttacking) return;

    // If the attack isn't flagged as active, bail out quickly
    


    // Always update the attack cooldown timer regardless of dash state

    _currentAttack.AttackTimer -= Time.fixedDeltaTime;

    // Windup: freeze character (hold them still during windup)
    float timeIntoAttack =_currentAttack.attackDuration- _currentAttack.AttackTimer ;
    if (_currentAttack.AttackTimer < 0)
    {   
        EndAttack();
        _currentAttack.AttackCooldownTimer = _currentAttack.AttackCooldown;
        _currentAttack.AttackOnCooldown = true;
        
        return;
        
    }
    

    if (timeIntoAttack <= _currentAttack.waitingTime)
    {
        if (_isGrounded)
            _rigidbody.linearVelocity = Vector2.zero;
        return;
        
    }

    HandleAttackHitbox();
    


        float dashDuration = Mathf.Max(0.0001f, 
        _currentAttack.AttackBoostDistance / Mathf.Max(0.0001f, _currentAttack.AttackBoostImpulse));

    if (timeIntoAttack > _currentAttack.waitingTime &&
        timeIntoAttack <= _currentAttack.waitingTime + dashDuration)
    {
        float baseBoost = _isGrounded ? _currentAttack.groundboost : _currentAttack.inairboost;

        // Scale vertical force by attack distance
        float distanceFactor = _currentAttack.AttackBoostDistance / Mathf.Max(0.0001f, _currentAttack.AttackBoostImpulse);
        float scaledVertical = baseBoost * distanceFactor;

        _rigidbody.linearVelocity = new Vector2(
            _currentAttack.AttackDashDir.x * _currentAttack.AttackBoostImpulse,
            _rigidbody.linearVelocity.y + scaledVertical
        );
    }
    else
    {
        
        EndAttack();
        //EndAttack();
    }
    

    // End dash after duration
    
}


// ───────────────────────────────────
// ATTACK COOLDOWN / END HANDLING
// ───────────────────────────────────
private void UpdateAttackCooldown()
{
    
    _currentAttack.AttackCooldownTimer -= Time.fixedDeltaTime;

    if (_currentAttack.AttackCooldownTimer <= 0)
    {
        // fully end the attack and reset states
        _currentAttack.AttackOnCooldown = false;
        _currentAttack.IsAttacking = false;
        
    }
}

private void EndAttack()
{
    // Clear dash state
    SetState(State.Idle);
    _IsAttacking = false;
    Destroy(debugattack);
    ResetGrav();
    _UpAttack.IsAttacking = false;

    _currentAttack.AttackOnCooldown = false;
    //_IsAttacking = false;
    if (airAttacks < maxAirAttacks ) afterattackfloat = _gravityParameters.attackFloatTime;
    else afterattackfloat = 0f;
     _currentAttack.IsAttacking = false;

    // Clear attack flags

    if (_HeavyAttack.currentcombo >2) 
    {
        _rigidbody.linearVelocity = new Vector2(-1*
            _currentAttack.AttackDashDir.x * _currentAttack.AttackBoostImpulse,
            0f
        );
        return;
    }

    _rigidbody.linearVelocity = new Vector2(
            _currentAttack.AttackDashDir.x * _currentAttack.AttackBoostImpulse,
            0f
        );
    

    // Give final retained momentum (same behavior as before)

    
        
    
}

#endregion
#region events




private void Attackreset()
{
    if (_LightAttack.comboCooldown > 0)
        {
            _LightAttack.comboCooldown -= Time.fixedDeltaTime;
            if (_LightAttack.comboCooldown <= 0)
            {
                _LightAttack.currentcombo = 0;
                _LightAttack.comboCooldown = 0;
            }
        }
        
    
        else if (_LightAttack.currentTimeBetweenAtk >0) 
            _LightAttack.currentTimeBetweenAtk -= Time.fixedDeltaTime;
        else if (_LightAttack.currentTimeBetweenAtk <=0)
            _LightAttack.currentcombo = 0;
        


        if (_HeavyAttack.comboCooldown > 0)
        {
            _HeavyAttack.comboCooldown -= Time.fixedDeltaTime;
            if (_HeavyAttack.comboCooldown <= 0)
            {
                _HeavyAttack.currentcombo = 0;
                _HeavyAttack.comboCooldown = 0;
            }
        }
        else if (_HeavyAttack.currentTimeBetweenAtk >0) 
            _HeavyAttack.currentTimeBetweenAtk -= Time.fixedDeltaTime;
        else if (_HeavyAttack.currentTimeBetweenAtk <=0)
            _HeavyAttack.currentcombo = 0;
}
        

// ───────────────────────────────────
// HITBOX (one-frame/simple approach)
// ───────────────────────────────────
private void HandleAttackHitbox()
{
    Collider2D[] enemies = Physics2D.OverlapBoxAll(
        attackpoint.position+ new Vector3(transform.localScale.x*_currentAttack.placement.x,_currentAttack.placement.y ,0),
        _currentAttack.size,
        0f
        
        
    );


    foreach (Collider2D enemy in enemies )
    {
        if(enemy.tag == "Ennemi")
        {
        bool test = enemy.GetComponent<AI>()._foreGroundAI;
        if (test != _isforground) return;

        enemy.GetComponent<Health>().TakeDamage(_currentAttack.damage);
        }
    }
}


// ───────────────────────────────────
// STOP DASH
// ───────────────────────────────────

private void StopShortDash()
{
    _IsAttacking = false;
    EndAttack();

    _rigidbody.linearVelocity = new Vector2(
        _currentAttack.AttackDashDir.x * _currentAttack.AttackBoostImpulse,
        0f
    );
}

void OnDrawGizmosSelected()
    {
        if (_HeavyAttack.viewhitbox) Gizmos.DrawWireCube(attackpoint.position+ new Vector3(transform.localScale.x*_HeavyAttack.placement.x,_HeavyAttack.placement.y ,0),(_HeavyAttack.size));
        if (_LightAttack.viewhitbox) Gizmos.DrawWireCube(attackpoint.position+ new Vector3(transform.localScale.x*_LightAttack.placement.x,_LightAttack.placement.y ,0),(_LightAttack.size));
        if (_UpAttack.viewhitbox) Gizmos.DrawWireCube(attackpoint.position+ new Vector3(transform.localScale.x*_UpAttack.placement.x,_UpAttack.placement.y ,0),(_UpAttack.size));
    }

public void OnDeath()
{
    if (_DeathLock) return;
    Debug.Log("Player has died.");
    _rigidbody.gravityScale = 400f;
    currentState = State.Death;
    _DeathLock = true;
    
}


#region knockback
private float knockduration = 0;
private bool recievingknockback = false;

public void Recieveknockback(Vector2 direction)
    {
        if (_DeathLock) return;
    
        if (direction == new Vector2()) 
        {
            direction = new Vector2(-_knockback.BaseHoriKnock*transform.localScale.x,_knockback.BaseVertKnock);
        }
        EndAttack();
        knockduration = _knockback.knockbacktime;
        _knockbackpower = direction;
         recievingknockback = true;
        ResetMouvement();
        //ResetGrav();
        
    }


public void Applyknockback()
    {
        if (_DeathLock) return;
        if(knockduration > 0)
        {
            knockduration -= Time.fixedDeltaTime;
            _knockbackpower -= new Vector2(_knockback.reducer,0);
            _rigidbody.linearVelocity += _knockbackpower;
            
        }
         recievingknockback = false;


    }

#endregion

  




    public void AirChecks()
    {
        if (_IsAttacking && !_isGrounded && airAttacks <= maxAirAttacks)
        {
            airAttacks += 1;



        }
        
        if (_dash.IsDashing && !_isGrounded && Airdash <= maxAirDash)
        {
            Airdash += 1;

        }
    }  

    

    #endregion 
    
    public void Interact()
    {
        Debug.Log("Player interact pressed");
        Collider2D collider = GetComponent<Collider2D>();
        LayerMask interactableLayer = collider.forceSendLayers;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.right * transform.localScale.x, 0.5f, interactableLayer);
        if (hit.collider.gameObject.tag == "interactable")
        {
            Debug.Log("this works");
            hit.collider.GetComponent<ChangePlan>().OnChangePlan(this.gameObject);
        }
    }



    #region --- System / Utility ---
    public void Pause() => Debug.Log("[PlayerCharacter] Game paused!");
    #endregion
}
