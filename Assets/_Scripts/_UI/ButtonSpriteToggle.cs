using UnityEngine;
using UnityEngine.UI;

public class ButtonSpriteToggle : MonoBehaviour
{
    [SerializeField] private Sprite _originalSprite;
    [SerializeField] private Sprite _secondarySprite;

    private Image _buttonImage;
    private PlayerInteractions _playerInteractions;
    private bool _lastState = false;

    private void Awake()
    {
        _buttonImage = GetComponent<Image>();


        _playerInteractions = GameObject.FindGameObjectWithTag("Player")?.GetComponent<PlayerInteractions>();

        if (_playerInteractions == null)
        {
            _playerInteractions = Object.FindFirstObjectByType<PlayerInteractions>();
        }
    }

    private void Update()
    {
        if (_playerInteractions == null || _buttonImage == null) return;

        bool isHolding = _playerInteractions.HaveObj;

        if (isHolding != _lastState)
        {
            UpdateVisual(isHolding);
            _lastState = isHolding;
        }
    }

    private void UpdateVisual(bool isHolding)
    {

        _buttonImage.sprite = isHolding ? _secondarySprite : _originalSprite;
    }
}