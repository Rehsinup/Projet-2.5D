using DG.Tweening;
using Unity.Mathematics;
using UnityEngine;

public class Boss_Rotate_Script : MonoBehaviour
{
    
    private Transform _player;
    private Vector3 newposition;
    private quaternion newRotation;
    Transform _selfObject ;
    //Transform ;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _player = FindFirstObjectByType<PlayerCharacter>().transform;
        _selfObject = gameObject.transform;
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log(_selfObject);
        newposition = new Vector3(_player.position.x,_selfObject.position.y,_selfObject.position.z);
        newRotation = new quaternion(0,_player.position.x,0 ,0);
        Debug.Log("this" + newRotation);
        _selfObject.position = newposition;
        _selfObject.DORotateQuaternion(newRotation, 1.0f);
        Debug.Log(_selfObject.rotation);
        
        
    }
}
