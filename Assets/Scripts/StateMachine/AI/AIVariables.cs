using UnityEngine;

[System.Serializable]
public class AIMouvementValues 
{
    [Header("Ground Mouvement Values")]
    public float MaxSpeed;
    public float Acceleration;
    public float MaxAcceleration;
    public AnimationCurve AccelerationRemapFromVelocityDot;
    [Header("Flying Mouvement Values")]
    public bool IsFlying = false;
    public float MaxHeightSpeed = 0.5f;
    public float HeightAcceleration = 1;
    public float MaxHeightAcceleration = 0.5f;
    public float SinWaveSpeed = 1f;
    public float HeightFollowMultiplier = 1f;
    [Header("Other")]
    public float FolloSpeedModifier = 1f;
    public float FleeRange = 0.5f;
    [Header("Ground Detection")]
    public Transform GroundDetection;
    [HideInInspector]public AnimationControleur animationControleur;
}

[System.Serializable]
public class AttaqueParameters
{
    [Header("General Attaque Parameters")]
    public float Damage;
    public float AttaqueRange = 1f;
    public float RecastTimer = 1f;
    public float hitAnimationDelay = 0f;
    //public Vector2 knockback;
    [Header("Range Attaque")]
    [Tooltip("Si vide Utilisera l'attaque mele")]
    public GameObject AttaquePrefab;
    public float ProjectileSpeed = 5f;
    [Header("Melee Attaque")]
    public Transform AttaquePoint;
    public float AttaqueRadius = 0.5f;
}

