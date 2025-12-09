using UnityEngine;


[RequireComponent(typeof(BoxCollider2D))]
public class CorruptPlatform : MonoBehaviour
{

    [SerializeField] private float  _multiplacatorfloat = 2f;
    public Health health ;
    private bool _istouching = false;


    private void Reset()
    {
        BoxCollider2D box = GetComponent<BoxCollider2D>();
        box.isTrigger = true;
    }
    private void Update()
    {
        return;
    }



    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {



            Health hp ;
            if (collision.gameObject.TryGetComponent<Health>(out hp))
            {
                //if (hp.TimerHp == true)
                hp.SetTimeDamageMult(_multiplacatorfloat);
                
                
                

            }
            

        }
        
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {

            Health hp ;
            if (collision.gameObject.TryGetComponent<Health>(out hp))
            {
                //if (hp.TimerHp == true)
                hp.SetTimeDamageMult(hp.getDEF());
                

            }
            

        }
        
    }

   
}
