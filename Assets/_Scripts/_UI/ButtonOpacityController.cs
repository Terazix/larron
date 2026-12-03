using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class ButtonOpacityController : MonoBehaviour
{
    [SerializeField] private List<Button> _buttonList = new List<Button>();
    [SerializeField] private Slider _opacitySlider;

    public List<Button> ButtonList
    {
        get => _buttonList;
        set => _buttonList = value;
    }

    public Slider OpacitySlider
    {
        get => _opacitySlider;
        set => _opacitySlider = value;
    }

    private void Start()
    {
        if (_opacitySlider != null)
        {
            _opacitySlider.onValueChanged.AddListener(delegate { UpdateButtonsOpacity(); });
        }
        if(SavingLocal.Instance != null)
            _opacitySlider.value = SavingLocal.Instance.LocalSave.SettingsData.Opacity;
    }

    public void UpdateButtonsOpacity()
    {
        if (_buttonList == null || _opacitySlider == null) return;

        float targetOpacity = _opacitySlider.value;

        foreach (Button button in _buttonList)
        {
            if (button != null)
            {
                Image buttonImage = button.GetComponent<Image>();
                if (buttonImage != null)
                {
                    Color currentColor = buttonImage.color;
                    currentColor.a = targetOpacity;
                    buttonImage.color = currentColor;
                }
            }
        }

        if (SavingLocal.Instance != null)
            SavingLocal.Instance.LocalSave.SettingsData.SetOpacity(targetOpacity);
    }

    private void OnDestroy()
    {
        if (_opacitySlider != null)
        {
            _opacitySlider.onValueChanged.RemoveAllListeners();
        }
    }
}