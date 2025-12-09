using BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2;
using UnityEngine;

public class Projectil : MonoBehaviour
{
    private float _damage;
    private float _speed;
    Collider2D _collider2D;
    private Rigidbody2D _body;
    LayerMask _targetLayer;

    private float _lifetime = 10f;

    public void Init(float damage, Transform target, float speed, LayerMask targetLayer)
    {
        _collider2D = gameObject.GetComponent<Collider2D>();
        _body = gameObject.GetComponent<Rigidbody2D>();
        _targetLayer = targetLayer;

        _targetLayer += LayerMask.GetMask("Player");
        _collider2D.forceSendLayers = _targetLayer;
        _collider2D.forceReceiveLayers = _targetLayer;
        _collider2D.contactCaptureLayers = _targetLayer;
        _collider2D.callbackLayers = _targetLayer;

        _damage = damage;
        _speed = speed;
        Vector2 myPosition = transform.position;

        Vector2 direction = (target.position - transform.position).normalized;

        _body.linearVelocity = direction * _speed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Health playerHealth = collision.gameObject.GetComponent<Health>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(_damage);
            }
        }
        Destroy(gameObject);
    }
    //private void OnTriggerEnter2D(Collider2D collision)
    //{
    //    Debug.Log(collision.gameObject.tag);
    //    if (collision.gameObject.CompareTag("Player"))
    //    {
    //        Health playerHealth = collision.gameObject.GetComponent<Health>();
    //        if (playerHealth != null)
    //        {
    //            playerHealth.TakeDamage(_damage);
    //        }
    //    }
    //    //Destroy(gameObject);
    //}

    private void Update()
    {
        _lifetime -= Time.deltaTime;
        if (_lifetime <= 0f)
        {
            Destroy(gameObject);
        }
    }
}


