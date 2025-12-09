using UnityEngine;

public class MirrorMovementSmooth : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 5f;
    public Vector3 positionOffset;

    private Vector3 lastTargetPos;
    private Vector3 fbxTargetPos;

    void Start()
    {
        lastTargetPos = target.position;
        fbxTargetPos = transform.position;
    }

    void Update()
    {
        // Calcul du delta en ignorant l'axe Y
        Vector3 delta = target.position - lastTargetPos;
        delta.y = 0f;

        fbxTargetPos += delta;

        lastTargetPos = target.position;

        // Calcul de la position finale, mais sans changer la hauteur actuelle de l'objet
        Vector3 finalPos = fbxTargetPos + target.TransformDirection(positionOffset);
        finalPos.y = transform.position.y;

        transform.position = Vector3.Lerp(transform.position, finalPos, smoothSpeed * Time.deltaTime);
    }
}
