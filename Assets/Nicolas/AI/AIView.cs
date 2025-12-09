using UnityEngine;

public class AIView : MonoBehaviour
{
    PolygonCollider2D viewCollider;
    private bool isPlayerInView;

    private void Awake()
    {
        viewCollider = GetComponent<PolygonCollider2D>();
        if (viewCollider == null)
        {
            Debug.LogError("PolygonCollider2D component is missing on AI view.");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInView = true;
            Debug.Log("Player entered AI view.");
        }
    }

    public bool IsPlayerInView()
    {
        return isPlayerInView;
    }
}
