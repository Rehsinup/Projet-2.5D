using UnityEngine;

public class RunParticle : MonoBehaviour
{
    [SerializeField] GameObject _particleSystem;
    [SerializeField] float _footTimings;

    private bool _isRunnig = false;
    private float time = 0;

    GameObject _gameObject;

    void Start()
    {
    }

    private void Update()
    {
        if (!_isRunnig)
            return;

        time += Time.deltaTime;

        if (time > _footTimings)
        {
            time = 0;
            _gameObject = Instantiate(_particleSystem);
            _gameObject.GetComponent<ParticleSystem>().Play();
        }
    }

    public void PlayRunParticle()
    {
        _isRunnig = true;
        time = 0;
    }
    public void StopRunParticle()
    {
        _isRunnig = false;
    }
}
