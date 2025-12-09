using System.Threading;
using UnityEngine;
using UnityEngine.Video;

public class StartMenuVideo : MonoBehaviour
{
    [SerializeField] VideoClip _start;
    [SerializeField] VideoClip _loop;
    [SerializeField] VideoPlayer _player;

    double timer = 0;
    bool _isLooping = false;

    void Start()
    {
        _player.clip = _start;
    }


    void Update()
    {
        timer += Time.deltaTime;

        if ((timer > _start.length) && !_isLooping)
        {
            _player.clip = _loop;
            _isLooping = true;
            _player.isLooping = true;
        }
    }
}
