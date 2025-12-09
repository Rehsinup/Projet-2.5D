using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class FightingZone : MonoBehaviour
{
    [SerializeField] GameObject _blocking;
    [SerializeField] CinemachineCamera _camera;
    [SerializeField] Transform _gameobjectToFind;
    [SerializeField] private List<AI> _ais;
    private List<bool> _aiDeads;


    void Start()
    {
        int i = 0;
        _aiDeads = new List<bool>();
        foreach (AI ai in _ais)
        {
            ai.SetFightingZoneIndex(i);
            i++;
            _aiDeads.Add(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            _blocking.SetActive(true);
            foreach (AI ai in _ais)
            {
                ai.SetStateMachine(true);
                ai.SetFightingZone(this);
            }
            _camera.Priority = 20;
        }
    }

    public void AIDead(int index)
    {
        bool allDead = true;
        _aiDeads[index] = true;
        foreach (bool aiDead in _aiDeads)
        {
            Debug.Log(aiDead);
            if (!aiDead)
            {
                allDead = false;
                break;
            }
        }
        if (allDead)
        {
            Debug.Log("All Dead");
            _blocking.SetActive(false);
            _camera.Priority = 0;
            Destroy(this.gameObject);
        }
    }
}
