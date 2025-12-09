using UnityEngine;

public class ChangePlan : MonoBehaviour
{
    [Header("Layer to change to")]
    [SerializeField] private bool ChangeToForeground = false;
    [SerializeField]LayerMask targetLayer;
    [Header("Z Offset to apply")]
    [SerializeField] float zOffset = 3f;
    [Header("Trigger Collider for debug")]
    [SerializeField] bool Ontrigger = true;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!Ontrigger)
            return;
        if (collision.gameObject.layer != LayerMask.NameToLayer("Player"))
            return;
        CapsuleCollider2D collider2D = collision.gameObject.GetComponent<CapsuleCollider2D>();
        if (collider2D != null)
        {
            collider2D.GetComponent<PlayerCharacter>()._isforground = ChangeToForeground;
            collider2D.forceSendLayers = targetLayer;
            collider2D.forceReceiveLayers = targetLayer;
            collider2D.contactCaptureLayers = targetLayer;
            collider2D.callbackLayers = targetLayer;
        }
        Vector3 playerPosition = collision.gameObject.transform.position;
        collision.gameObject.transform.position = new Vector3(playerPosition.x, playerPosition.y, playerPosition.z + zOffset);
    }

    public void OnChangePlan(GameObject player)
    {
        if (player.layer != LayerMask.NameToLayer("Player"))
            return;
        CapsuleCollider2D collider2D = player.GetComponent<CapsuleCollider2D>();
        if (collider2D != null)
        {
            collider2D.GetComponent<PlayerCharacter>()._isforground = ChangeToForeground;
            collider2D.forceSendLayers = targetLayer;
            collider2D.forceReceiveLayers = targetLayer;
            collider2D.contactCaptureLayers = targetLayer;
            collider2D.callbackLayers = targetLayer;
        }
        Vector3 playerPosition = player.transform.position;
        player.transform.position = new Vector3(playerPosition.x, playerPosition.y, playerPosition.z + zOffset);
    }

}
