using UnityEngine;

public class HitAction : StateAction
{
    Rigidbody2D _rigidbody;
    AnimationControleur _animationControleur;
    AttaqueParameters _attaque;
    Transform _targetPosition;
    LayerMask _targetLayer;

    public HitAction(string name, Rigidbody2D rigidbody,Transform Target, AnimationControleur animationControleur, AttaqueParameters attaqueParameters, LayerMask targetLayer) : base(name)
    {
        _rigidbody = rigidbody;
        _animationControleur = animationControleur;
        _rigidbody.linearVelocity = Vector2.zero;
        _attaque = attaqueParameters;
        _targetPosition = Target;
        _targetLayer = targetLayer;
    }

    public override void Init()
    {
        base.Init();
        _animationControleur.PlayAnimation("Hit");

        Hit();
    }

    public override void Run(float deltaTime)
    {
        base.Run(deltaTime);

    }

    public override void FixedRun(float fixedDeltaTime)
    {
        base.FixedRun(fixedDeltaTime);

        _rigidbody.linearVelocity = Vector2.zero;
    }

    private void Hit()
    {

        if (_attaque.AttaquePrefab != null)
        {
            Vector2 normalised = new Vector2(_rigidbody.position.x, _rigidbody.position.y) + new Vector2(_targetPosition.position.x, _targetPosition.position.y);
            normalised = normalised.normalized;
            float angle = Mathf.Atan2(normalised.y, normalised.x) * Mathf.Rad2Deg;
            
            GameObject attaqueInstance = GameObject.Instantiate(_attaque.AttaquePrefab, _rigidbody.gameObject.transform.position, Quaternion.Euler(0.0f, 0f, angle ));
            Projectil projectil = attaqueInstance.GetComponent<Projectil>();

            if (projectil != null)
            {
                projectil.Init(_attaque.Damage, _targetPosition, _attaque.ProjectileSpeed, _targetLayer);
            }
        }
        else
        {
            Collider2D[] hitColliders = Physics2D.OverlapCircleAll(_attaque.AttaquePoint.position, _attaque.AttaqueRadius);
            foreach (Collider2D hitCollider in hitColliders)
            {
                if (hitCollider.CompareTag("Player"))
                {
                    Health player = hitCollider.GetComponent<Health>();
                    if (player != null)
                    {
                        //fonctionne pas je crois
                        Debug.Log("Hit player with melee attack for " + _attaque.Damage + " damage.");
                        player.TakeDamage(_attaque.Damage);
                    }
                }
            }
        }
    }
}
