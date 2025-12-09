using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class TowerRotation : MonoBehaviour
{
    [System.Serializable]
    public struct TowerRota
    {
        public GameObject ObjectToTurn;
        public float Duration;
        public Vector3 StartRotation;
        public Vector3 EndRotation;

    }
    [SerializeField] private List<TowerRota> Rotations;
    [SerializeField] private GameObject[] Cones;
    [SerializeField] private float ConeRotationSpeed = 1f;
    [SerializeField] private Vector2 starEndAngle;
    private Dictionary<GameObject, float> offsets = new Dictionary<GameObject, float>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (Rotations == null)
        {
            Debug.LogError("ObjectToTurn is not assigned in TowerRotation script.");
            return;
        }
        foreach (TowerRota rota in Rotations)
        {
            rota.ObjectToTurn.transform.localRotation = Quaternion.Euler(rota.StartRotation);
            rota.ObjectToTurn.transform.DORotate(rota.EndRotation, rota.Duration, RotateMode.FastBeyond360).SetLoops(-1).SetEase(Ease.Linear);
        }

        foreach (GameObject cone in Cones)
        {
            if (cone == null) continue;
            offsets[cone] = UnityEngine.Random.Range(0f, 20f);
        }
    }

    // Update is called once per frame

    void Update()
    {
        foreach (GameObject cone in Cones)
        {
            if (cone == null) 
                continue;

            float t = Mathf.PingPong((Time.time + offsets[cone]) * ConeRotationSpeed, 1f);
            float rot = Mathf.Lerp(starEndAngle.x, starEndAngle.y, t);

            cone.transform.localRotation = Quaternion.Euler(0, 0, rot);

        }
    }
}

