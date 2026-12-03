using UnityEngine;
using UnityEngine.UI;

public class ButtonInteractionDisplay : MonoBehaviour
{
    [SerializeField] private Sprite _interactSprite;
    [SerializeField] private Sprite _launchSprite;

    private Image _buttonImage;

    public Sprite InteractSprite { get => _interactSprite; set => _interactSprite = value; }
    public Sprite LaunchSprite { get => _launchSprite; set => _launchSprite = value; }

    private void Awake()
    {
        _buttonImage = GetComponent<Image>();
    }

    public void UpdateVisualState(bool isHoldingItem)
    {
        if (_buttonImage == null) return;

        _buttonImage.sprite = isHoldingItem ? _launchSprite : _interactSprite;
    }
}