using UnityEngine;
using UnityEngine.UI;

public class UIPersistentSelection : MonoBehaviour
{
    [SerializeField] private Sprite _normalSprite;
    [SerializeField] private Sprite _selectedSprite;

    private Image _buttonImage;
    private static UIPersistentSelection _currentSelected;

    public Sprite NormalSprite
    {
        get => _normalSprite;
        set => _normalSprite = value;
    }

    public Sprite SelectedSprite
    {
        get => _selectedSprite;
        set => _selectedSprite = value;
    }

    private void Awake()
    {
        _buttonImage = GetComponent<Image>();

        Button button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(SelectButton);
        }
    }

    public void SelectButton()
    {
        if (_currentSelected != null)
        {
            _currentSelected._buttonImage.sprite = _currentSelected.NormalSprite;
        }

        _currentSelected = this;
        _buttonImage.sprite = _selectedSprite;
    }
}