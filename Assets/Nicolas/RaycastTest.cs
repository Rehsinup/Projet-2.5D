using UnityEngine;
using static Unity.VisualScripting.Member;

public class RaycastTest : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, transform.right, 5, LayerMask.GetMask("Player"), 3); 
        Debug.DrawRay(transform.position + new Vector3(1, 0, 0), transform.right * 5, Color.red);

        if (hit.collider != null && hit.collider.gameObject != gameObject)
        {
            Debug.Log("Touché : " + hit.collider.name);
        }
    }
}
