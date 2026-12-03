using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UIScaleController : MonoBehaviour
{
    [Header("Sliders")]
    [SerializeField] private Slider _buttonSizeSlider;
    [SerializeField] private Slider _joystickSizeSlider;

    [Header("UI Elements")]
    [SerializeField] private List<RectTransform> _buttonsToScale = new List<RectTransform>();

    [SerializeField] private RectTransform _joystickBg;
    [SerializeField] private RectTransform _joystickHandle;
    [SerializeField] private RectTransform _clickArea;

    public Slider ButtonSizeSlider { get => _buttonSizeSlider; set => _buttonSizeSlider = value; }
    public Slider JoystickSizeSlider { get => _joystickSizeSlider; set => _joystickSizeSlider = value; }
    public List<RectTransform> ButtonsToScale { get => _buttonsToScale; set => _buttonsToScale = value; }

    public RectTransform JoystickBg { get => _joystickBg; set => _joystickBg = value; }
    public RectTransform JoystickHandle { get => _joystickHandle; set => _joystickHandle = value; }
    public RectTransform ClickArea { get => _clickArea; set => _clickArea = value; }

    private void Awake()
    {
        if (_buttonSizeSlider != null)
        {
            _buttonSizeSlider.minValue = 0.5f;
            _buttonSizeSlider.maxValue = 1.5f;
            _buttonSizeSlider.onValueChanged.AddListener(UpdateButtonScale);
        }

        if (_joystickSizeSlider != null)
        {
            _joystickSizeSlider.minValue = 0.5f;
            _joystickSizeSlider.maxValue = 1.5f;
            _joystickSizeSlider.onValueChanged.AddListener(UpdateJoystickScale);
        }
    }

    private void Start()
    {
        if (_buttonSizeSlider != null) UpdateButtonScale(_buttonSizeSlider.value);
        if (_joystickSizeSlider != null) UpdateJoystickScale(_joystickSizeSlider.value);
    }

    public void UpdateButtonScale(float newScale)
    {
        Vector3 targetScale = new Vector3(newScale, newScale, 1f);
        foreach (RectTransform button in _buttonsToScale)
        {
            if (button != null) button.localScale = targetScale;
        }
    }

    public void UpdateJoystickScale(float newScale)
    {
        Vector3 targetScale = new Vector3(newScale, newScale, 1f);

        if (_joystickBg != null) _joystickBg.localScale = targetScale;
        if (_joystickHandle != null) _joystickHandle.localScale = targetScale;
        if (_clickArea != null) _clickArea.localScale = targetScale;
    }

    private void OnDestroy()
    {
        if (_buttonSizeSlider != null) _buttonSizeSlider.onValueChanged.RemoveListener(UpdateButtonScale);
        if (_joystickSizeSlider != null) _joystickSizeSlider.onValueChanged.RemoveListener(UpdateJoystickScale);
    }
}