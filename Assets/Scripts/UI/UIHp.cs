using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIHp : MonoBehaviour
{
    [SerializeField] private Health _HpPlayer;
    [SerializeField] private TMP_Text _HpText;
    [SerializeField] private float _maxHP = 400f;
    [SerializeField] List<Sprite> _hpBar;

    Image _HpImage;
    float _count;

    private void Awake()
    {
        _HpImage = GetComponent<Image>();
    }

    private void Start()
    {
        _count = _maxHP / (_hpBar.Count-1);
        Debug.Log(_count);
    }

    public void SetCurrentHP(float hp)
    {
        PrintHp(hp);

        int hpIndex = 0;
        if (hp > 0)
            hpIndex = Mathf.FloorToInt(hp / _count)+1;

        if (hpIndex >= _hpBar.Count)
            hpIndex = _hpBar.Count-1;
        else if (hpIndex < 0) //Bah je ne sais pas pourquoi il veux pas init correctement *shrug*
            hpIndex = _hpBar.Count - 1;

        _HpImage.sprite = _hpBar[hpIndex];
    }

    private void PrintHp(float hp)
    {
        int s = Mathf.FloorToInt(hp % 60);
        int m = Mathf.FloorToInt(hp / 60);
        m = Mathf.FloorToInt(m % 60);
        int h = Mathf.FloorToInt(hp / 3600);

        _HpText.text = h + "h" + m + "m" + s + "s";
    }

    public void SetMaxHP(float hp)
    {
        _maxHP = hp;
    }
}
