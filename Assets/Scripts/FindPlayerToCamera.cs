using Unity.Cinemachine;
using UnityEngine;

public class FindPlayerToCamera : MonoBehaviour
{
    void Start()
    {
        CinemachineCamera cam = GetComponent<CinemachineCamera>();
        Transform player = FindFirstObjectByType<PlayerCharacter>().gameObject.transform;

        cam.Follow = player;
    }
}
