using UnityEngine;
using UnityEngine.UI;

public class SliderThresholdController : MonoBehaviour
{
    [SerializeField] private GameObject _targetGameObject;
    [SerializeField] private Slider _uiSlider;
    [SerializeField] private float _activationThreshold = 0.8f;

    public GameObject TargetGameObject
    {
        get { return _targetGameObject; }
        set { _targetGameObject = value; }
    }

    public Slider UiSlider
    {
        get { return _uiSlider; }
        set { _uiSlider = value; }
    }

    public float ActivationThreshold
    {
        get { return _activationThreshold; }
        set { _activationThreshold = value; }
    }

    private void Awake()
    {
        if (_uiSlider != null)
        {
            _uiSlider.onValueChanged.AddListener(UpdateGameObjectVisibility);

            UpdateGameObjectVisibility(_uiSlider.value);
        }
    }

    private void OnDestroy()
    {
        if (_uiSlider != null)
        {
            _uiSlider.onValueChanged.RemoveListener(UpdateGameObjectVisibility);
        }
    }

    private void UpdateGameObjectVisibility(float currentSliderValue) 
    {
        if (_targetGameObject != null)
        {
            bool shouldBeActive = currentSliderValue >= _activationThreshold;

            _targetGameObject.SetActive(shouldBeActive);
        }
    }
}