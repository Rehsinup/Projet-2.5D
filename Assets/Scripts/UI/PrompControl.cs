using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class PrompControl : MonoBehaviour
{
    [Header("Images")]
    [SerializeField] private Image left;
    [SerializeField] private Image right;
    [SerializeField] private Image up;
    [SerializeField] private Image down;
    [Header("Control")]
    [SerializeField] private Sprite on;
    [SerializeField] private Sprite off;

    [SerializeField] Vector2Int defaultValue;

    Sequence sequenceAlpha;

    void Start()
    {
        SetValue(defaultValue);
    }

    public void SetValue(Vector2Int value)
    {
        left.sprite = off;
        right.sprite = off;
        up.sprite = off;
        down.sprite =  off;

        Image selection = GetImage(value);
        if (selection != null)
        {
            selection.sprite = on;

            if (sequenceAlpha != null) 
                sequenceAlpha.Kill();

            sequenceAlpha = DOTween.Sequence();
            sequenceAlpha.Append(selection.DOFade(0.25f, 1f));
            sequenceAlpha.Append(selection.DOFade(1f, 1f));

            sequenceAlpha.SetLoops(-1);
        }
    }

    private Image GetImage(Vector2Int value)
    {
        if (value.x == -1)
            return left;
        else if (value.x == 1)
            return right;
        else if (value.y == 1)
            return up;
        else if (value.y == -1)
            return down;
        return null;
    }

}
