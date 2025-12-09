using UnityEngine;
using UnityEngine.UI;

public class FlashImage : MonoBehaviour
{
    [SerializeField] Image _self;
    [SerializeField] Sprite _startImage;
    [SerializeField] Sprite _imageToFashes;
    [SerializeField] Vector2 _randomRangeWaitingTime;
    [SerializeField] Vector2 _randomRangeFlashTime;

    float _time = 0, _timeToWaits = 0;
    bool _isFashing = false;

    void Start()
    {
        _self.sprite = _startImage;
        _timeToWaits = Random.Range(_randomRangeWaitingTime.x, _randomRangeWaitingTime.y);
    }

    void Update()
    {
        _time += Time.deltaTime;

        if ( _time > _timeToWaits )
        {
            if (!_isFashing) 
            {
                _self.sprite = _imageToFashes;
                _timeToWaits = Random.Range(_randomRangeFlashTime.x,_randomRangeFlashTime.y);
            }
            else
            {
                _self.sprite = _startImage;
                _timeToWaits = Random.Range(_randomRangeWaitingTime.x, _randomRangeWaitingTime.y);
            }
            _isFashing = !_isFashing;
            _time = 0;
        }
    }
}
