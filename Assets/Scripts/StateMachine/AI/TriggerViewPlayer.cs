using UnityEngine;
using UnityEngine.Rendering.Universal;

public class TriggerViewPlayer : MonoBehaviour
{
    public bool _playerInView = false;
    bool _isForeground = false;

    public void SetForeground(bool foreground)
    {
        _isForeground = foreground;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") == true && collision.GetComponent<PlayerCharacter>()?._isforground == _isForeground)
        {
            Debug.Log("player in vision");
            _playerInView = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") == true && collision.GetComponent<PlayerCharacter>()?._isforground == _isForeground)
        {
            Debug.Log("player not vision");
            _playerInView = false;
        }
    }

    public ref bool GetPlayerInView()
    {
        return ref _playerInView;
    }
    public void SetLayer(int layer)
    {
        gameObject.layer = layer;
    }
}
