using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    [SerializeField] private float health = 10;
    [SerializeField] private float immuneTimer = 1.0f;
    [SerializeField] private UnityEvent OnDeath;
    [SerializeField] private UnityEvent<Vector2> Onhit;
    [SerializeField] private UnityEvent<float> OnChangeHP;

    // Timer HP
    [SerializeField] public bool TimerHp = false;

    private bool _isImmune = false;
    private float _timer = 0.0f;

    [SerializeField] float _timeDamageMult =1;
    [SerializeField] private float defdmgmult = 0;

    //AI
    bool _isAI = false;

 
    void Start()
    {
        if (!_isAI)
        {
            FindFirstObjectByType<UIHp>()?.SetMaxHP(health);
            FindFirstObjectByType<UIHp>()?.SetCurrentHP(health);
        }
    }

    public void SetAi(bool v)
    {
        _isAI = v;

    }


    void Update()
    {
        if (TimerHp && health >0)
            health -= Time.deltaTime*_timeDamageMult;
        

        if (_isImmune)
        {
            _timer -= Time.deltaTime;
            if (_timer < 0)
            {
                _timer = 0.0f;
                _isImmune = false;
            }
        }
        if (_timeDamageMult > defdmgmult )
            Onhit.Invoke(new Vector2());
    }



    public void TakeDamage(float amount , Vector2 knockback)
    {
        if (_isImmune) 
            return;

        health -= amount;
        _timer = immuneTimer;
        _isImmune =true;



        if (health <= 0)
        {
            health = 0;
            OnDeath.Invoke();
        }

        Debug.Log($"{gameObject.name} took {amount} damage. HP left: {health}");
        
        Onhit.Invoke(knockback);
        OnChangeHP.Invoke(health);
    }
    public void TakeDamage(float amount)
    {
        TakeDamage(amount, new Vector2());
    }
    public void AddHealth(float amount)
    {
        health += amount;
        OnChangeHP.Invoke(health);
    }
    public void gainImmunity()
    {
        _isImmune = true;
    }


    public float GetHealth()
    {
        return health;
    }

    public void SetTimeDamageMult(float timeDamageMult)
    {
        _timeDamageMult = timeDamageMult;
    }
    public float GetImmuneTime()
    {
        return immuneTimer;
    }

    // A voir
    public bool IsImmune()
    {
        return _isImmune;
    }
    // A supp
    public void loseImmunity()
    {
        _timer = 1;
    }

    public float getDEF()
    {
        return defdmgmult;
    }
    

}
