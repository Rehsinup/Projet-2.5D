using System.Collections;
using UnityEngine;

public class DebugPlayerMouvement : MonoBehaviour
{
    [SerializeField] GameObject _point;
    [SerializeField] float _duration;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        StartCoroutine(pointTray(_point, transform.position, _duration));
    }

    IEnumerator pointTray(GameObject obj, Vector3 position, float duration)
    {
        GameObject gameObject = Instantiate(obj, position, Quaternion.identity);
        yield return new WaitForSeconds(duration);
        Destroy(gameObject);
    }
}
