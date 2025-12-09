using DG.Tweening.Core;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

public class AI : MonoBehaviour
{

    private StateMachine _stateMachine;

    [Header("Fighting Zone AI")]
    [SerializeField] private bool _isFightingZone = false;

    [SerializeField] private AIMouvementValues _aiMouvementValues;
    [SerializeField] AttaqueParameters _attaqueParameters;
    [Header("AI Values")]

    [Header("Patrol Points")]
    [SerializeField] Transform _left;
    [SerializeField] Transform _right;

    [Header("Target")]
    [SerializeField] private Transform _targetToFollow;
    [SerializeField] private float _followTime = 10f;

    [Header("Systeme")]
    [SerializeField] public bool _foreGroundAI = true;
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private TriggerViewPlayer _viewCollider;
    [SerializeField] private Collider2D _Zone;
    [SerializeField] private SpriteRenderer _spriteRenderer;

    [SerializeField] AnimationControleur _animationControleur;
    LayerMask _targetLayer;

    private Health _hp;
    FightingZone _fightingZone;
    private Vector2 _knockbackToAdd;
    float _timer = 0;

    private void Awake()
    {
        _hp = GetComponent<Health>();
        if (_hp == null)
        {
            Debug.LogError("No Health component found on AI GameObject.");
        }
        else
            _hp.SetAi(true);
    }

    void Start()
    {
        GetNewMat();
        _viewCollider?.SetForeground(_foreGroundAI);
        if (_foreGroundAI)
            _viewCollider?.SetLayer(LayerMask.NameToLayer("Foreground"));
        else
            _viewCollider?.SetLayer(LayerMask.NameToLayer("Background"));

        BoxCollider2D collider2D = gameObject.GetComponent<BoxCollider2D>();
        _aiMouvementValues.animationControleur = _animationControleur;

        LayerMask targetLayer = new LayerMask();
        if (_foreGroundAI)
        {
            targetLayer += LayerMask.GetMask("Foreground");
        }
        else
        {
            targetLayer += LayerMask.GetMask("Background");
        }
        collider2D.forceSendLayers = targetLayer;
        collider2D.forceReceiveLayers = targetLayer;
        collider2D.contactCaptureLayers = targetLayer;
        collider2D.callbackLayers = targetLayer;
        _targetLayer = targetLayer;

        GameObject Player = FindAnyObjectByType<PlayerCharacter>().gameObject;
        _targetToFollow = Player.transform;
        
        InitStateMachine();
    }

    // Update is called once per frame
    void Update()
    {
        _stateMachine.Update();

    }

    void FixedUpdate()
    {
        _stateMachine.FixedUpdate();

        if (_stateMachine.isPause)
            _rb.linearVelocity = _knockbackToAdd;

        if  (_timer < _hp.GetImmuneTime())
        {
            _timer += Time.deltaTime;
        }
        else
        {
            _stateMachine.isPause = false;
        }
    }

    public void InitStateMachine()
    {
        if (_isFightingZone == false)
            BasicAI();
        else
            FightingZoneAI();

    }

    private void BasicAI()
    {
        //State Definitions
        PatrolAction patrol = new PatrolAction("Patrol", _left.position, _right.position, _rb, _aiMouvementValues, transform);
        FollowTargetAction followPlayer = new FollowTargetAction("FollowTarget", _rb, transform, _targetToFollow, _aiMouvementValues);
        FleeTargetAction fleeTarget = new FleeTargetAction("FleeTarget", _rb, transform, _targetToFollow, _aiMouvementValues);
        HitAction hit = new HitAction("Hit", _rb, _targetToFollow, _aiMouvementValues.animationControleur, _attaqueParameters, _targetLayer);
        FollowTargetAction returnToRight = new FollowTargetAction("ReturnToRight", _rb, transform, _right, _aiMouvementValues);
        AnimationLunchAction animationLunch = new AnimationLunchAction("LuncheInt", _animationControleur, "Hit", _rb);


        //State Transitions & Connections
        // PatrolAction --> FollowPlayer
        ViewPlayerTransition viewPlayer = new ViewPlayerTransition(followPlayer, _viewCollider);
        patrol.AddTransition(viewPlayer);
        // FollowPlayer --> FleePlayer
        DistanceTransition distanceToFlee = new DistanceTransition(fleeTarget, transform, _targetToFollow, _aiMouvementValues.FleeRange);
        followPlayer.AddTransition(distanceToFlee);
        // FollowPlayer --> ReturnToPatrolAction
        TimeTransition timeFollow = new TimeTransition(returnToRight, _followTime);
        followPlayer.AddTransition(timeFollow);
        PlayerLeaveZoneTransition playerLeaveZone = new PlayerLeaveZoneTransition(returnToRight, _Zone);
        followPlayer.AddTransition(playerLeaveZone);
        // ReturnToPatrolAction --> PatrolAction
        CloseToPointTransition closeToPatrol = new CloseToPointTransition(patrol, transform, _right, 0.3f);
        returnToRight.AddTransition(closeToPatrol);
        // FollowPlayer --> AnomationLunch
        DistanceTransition distanceToHit = new DistanceTransition(animationLunch, transform, _targetToFollow, _attaqueParameters.AttaqueRange);
        followPlayer.AddTransition(distanceToHit);
        // AnomationLunch --> HitPlayer
        TimeTransition delayAnimation = new TimeTransition(hit, _attaqueParameters.hitAnimationDelay);
        animationLunch.AddTransition(delayAnimation);
        // HitPlayer --> FollowPlayer
        TimeTransition timeHit = new TimeTransition(followPlayer, _attaqueParameters.RecastTimer);
        hit.AddTransition(timeHit);
        // FleePlayer --> HitPlayer
        DistanceTransition distanceToHitFromFlee = new DistanceTransition(hit, transform, _targetToFollow, _attaqueParameters.AttaqueRange, _aiMouvementValues.FleeRange);
        fleeTarget.AddTransition(distanceToHitFromFlee);

        //State Machine Initialization
        _stateMachine = new StateMachine(returnToRight);
        _stateMachine.isActive = true;
    }

    private void FightingZoneAI()
    {
        //State Definitions
        FollowTargetAction followPlayer = new FollowTargetAction("FollowTarget", _rb, transform, _targetToFollow, _aiMouvementValues);
        FleeTargetAction fleeTarget = new FleeTargetAction("FleeTarget", _rb, transform, _targetToFollow, _aiMouvementValues);
        HitAction hit = new HitAction("Hit", _rb, _targetToFollow, _aiMouvementValues.animationControleur, _attaqueParameters, _targetLayer);
        AnimationLunchAction animationLunch = new AnimationLunchAction("LuncheInt", _animationControleur, "Hit", _rb);

        //State Transitions & Connections
        // FollowPlayer --> FleePlayer
        DistanceTransition distanceToFlee = new DistanceTransition(fleeTarget, transform, _targetToFollow, _aiMouvementValues.FleeRange);
        followPlayer.AddTransition(distanceToFlee);
        // FollowPlayer --> AnomationLunch
        DistanceTransition distanceToHit = new DistanceTransition(animationLunch, transform, _targetToFollow, _attaqueParameters.AttaqueRange);
        followPlayer.AddTransition(distanceToHit);
        // AnomationLunch --> HitPlayer
        TimeTransition delayAnimation = new TimeTransition(hit, _attaqueParameters.hitAnimationDelay);
        animationLunch.AddTransition(delayAnimation);
        // HitPlayer --> FollowPlayer
        TimeTransition timeHit = new TimeTransition(followPlayer, _attaqueParameters.RecastTimer);
        hit.AddTransition(timeHit);
        // FleePlayer --> HitPlayer
        DistanceTransition distanceToHitFromFlee = new DistanceTransition(hit, transform, _targetToFollow, _attaqueParameters.AttaqueRange, _aiMouvementValues.FleeRange);
        fleeTarget.AddTransition(distanceToHitFromFlee);

        //State Machine Initialization
        _stateMachine = new StateMachine(followPlayer);
        _stateMachine.isActive = false;
    }

    public void Death()
    {
        _stateMachine.isActive = false;
        _animationControleur.PlayAnimation("Death");

        Destroy(this.gameObject, 3f);
        if (_fightingZone)
            _fightingZone.AIDead(fightingZoneIndex);
        _rb.linearVelocity = Vector2.zero;
    }

    public void SetStateMachine(bool active)
    {
        _stateMachine.isActive = active;
    }

    public void SetFightingZone(FightingZone zone)
    {
        _fightingZone = zone;
    }

    private void GetNewMat()
    {
        if (_spriteRenderer != null) 
        {
            _spriteRenderer.material = new Material(_spriteRenderer.sharedMaterial);
        }
        else
        {
            Debug.Log(gameObject + " SpriteRenderer Null");
        }
    }

    int fightingZoneIndex = 0;
    public void SetFightingZoneIndex(int index)
    {
        fightingZoneIndex = index;
    }

    public void OnTakeDamage(Vector2 knockbackDirection)
    {
        if (!_stateMachine.isActive)
            return;

        _stateMachine.isPause = true;
        _knockbackToAdd = knockbackDirection;
    }

}
