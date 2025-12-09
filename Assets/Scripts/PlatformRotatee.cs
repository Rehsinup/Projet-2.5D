using System.Runtime.CompilerServices;
using BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject;
using BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform;
using UnityEditor.UI;
using UnityEngine;

public class PlatformRotatee : MonoBehaviour
{
    private Collider2D _collider;
    private float PosX;
    [SerializeField] private float DistanceToMove = 20;
    [SerializeField] private float Platformmultiplyer = 5;
    private Transform _player;
    Transform _parent;


    void Start()
    {
        _player = FindFirstObjectByType<PlayerCharacter>().transform;
        _parent = transform.parent;
    }

    //void Update() {Debug.Log("Parent Pos Runtime: " + transform.parent.position);}



    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            //Debug.Log(_parent.position);

            Vector3 newposition = Vector3.zero;

            if (_player.position.x >= _parent.position.x)
            {
                newposition = new Vector3((DistanceToMove*Platformmultiplyer), 0, 0);
                
            }
            else if (_player.position.x <= _parent.position.x)
            {
                newposition = new Vector3((DistanceToMove*Platformmultiplyer*-1), 0, 0);
                
            }

            //Debug.Log(DistanceToMove*Platformmultiplyer);
            //Debug.Log(_parent.position);
            

            _parent.position += newposition;
        }
    }
}
