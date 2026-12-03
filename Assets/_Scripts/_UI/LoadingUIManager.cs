using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LoadingUIManager : MonoBehaviour
{
    [SerializeField] private Image _loadingSlider;
    [SerializeField] private TextMeshProUGUI _progressTextValue;

    //public Slider LoadingSlider { get => _loadingSlider; set => _loadingSlider = value; }
    public TextMeshProUGUI ProgressTextValue { get => _progressTextValue; set => _progressTextValue = value; }

    // Initialization
    private void OnEnable()
    {
        if (SceneManager.Instance != null)
        {
            SceneManager.Instance.OnProgressUpdated += UpdateProgress;
        }

        UpdateProgress(0f);
    }

    // Cleanup
    private void OnDisable()
    {
        if (SceneManager.Instance != null)
        {
            SceneManager.Instance.OnProgressUpdated -= UpdateProgress;
        }
    }

    // UI Update Logic
    private void UpdateProgress(float progressValue)
    {
        if (_loadingSlider != null)
        {
            _loadingSlider.fillAmount = progressValue;
        }

        if (_progressTextValue != null)
        {
            int displayPercentage = Mathf.RoundToInt(progressValue * 100f);
            _progressTextValue.text = displayPercentage.ToString();
        }
    }
}