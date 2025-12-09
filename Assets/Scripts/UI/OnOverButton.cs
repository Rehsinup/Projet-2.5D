using TMPro;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class OnOverButton : MonoBehaviour , IPointerEnterHandler , IPointerExitHandler
{
    [SerializeField] TMP_Text _text;
    [SerializeField] Color _targetColor;

    [SerializeField] Animator _myController;
    [SerializeField] Animator _otehrController;

    Color _baseColor;

    public void OnPointerEnter(PointerEventData eventData)
    {
        _text.color = _targetColor;
        if (_myController != null )
            _myController.SetBool("IsOver", true);
        if (_otehrController != null )
            _otehrController.SetBool("NotOver", true);

    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _text.color = _baseColor;
        if (_myController != null)
            _myController.SetBool("IsOver", false);
        if (_otehrController != null)
            _otehrController.SetBool("NotOver", false);

    }

    private void Start()
    {
        _baseColor = _text.color;
    }
}
