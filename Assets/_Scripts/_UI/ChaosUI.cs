using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChaosUI : MonoBehaviour
{
    [Header("System")]
    [SerializeField] private ChaosSystem _chaosSystem;
    [SerializeField] private Animator _animator;

    [Header("UI Elements")]
    [SerializeField] private Slider _chaosSlider;
    [SerializeField] private Image _chaosImage;
    [SerializeField] private TextMeshProUGUI _scoreText;

    [Header("Chaos Images")]
    [SerializeField] private Sprite _imageLevel1;
    [SerializeField] private Sprite _imageLevel2;
    [SerializeField] private Sprite _imageLevel3;

    [Header("Image Thresholds (Percentage)")]
    [Range(0f, 1f)]
    [SerializeField] private float _thresholdImage2 = 0.31f;

    [Range(0f, 1f)]
    [SerializeField] private float _thresholdImage3 = 0.71f;

    private int _currentShowPoint;
    private int _currentShowScore;

    private void Start()
    {
        ChaosSystem.Instance.SetSlider(_chaosSlider);
        _currentShowPoint = SavingLocal.Instance.LocalSave.LarronData.ChaosPoint;
        _currentShowScore = SavingLocal.Instance.LocalSave.LarronData.Score;


        _chaosSlider.maxValue = (float)SavingLocal.Instance.LocalSave.LarronData.MaxChaosPoint;
        _chaosSlider.value = (float)_currentShowPoint;

        _scoreText.text = $"{_currentShowPoint + _currentShowScore}";
        float percentage = _chaosSlider.value / _chaosSlider.maxValue;
        UpdateChaosImage(percentage);
    }

    private void FixedUpdate()
    {

        if (ChaosSystem.Instance == null || _chaosSlider == null || _chaosImage == null) return;

        int currentChaos = ChaosSystem.Instance.GetCurrentChaos();
        int currentScore = ChaosSystem.Instance.GetScore();

        if (currentChaos == _currentShowPoint && currentScore == _currentShowScore)
        {
            return;
        }

        _animator.SetTrigger("Add");

        _currentShowPoint = currentChaos;
        _currentShowScore = currentScore;

        float fCurrentChaos = (float)currentChaos;
        float maxChaos = (float)ChaosSystem.Instance.GetMaxChaos();

        _chaosSlider.maxValue = maxChaos;
        _chaosSlider.value = fCurrentChaos;

        _scoreText.text = $"{_currentShowPoint + _currentShowScore}";

        float percentage = 0f;
        if (maxChaos > 0)
        {
            percentage = fCurrentChaos / maxChaos;
        }

        UpdateChaosImage(percentage);
    }

    public void UpdateChaosImage(float percentage)
    {
        if (percentage < _thresholdImage2)
        {
            _chaosImage.sprite = _imageLevel1;
            SoundSystem.Instance.PlayMusic("M_Gameplay_1");
        }
        else if (percentage >= _thresholdImage2 && percentage < _thresholdImage3)
        {
            _chaosImage.sprite = _imageLevel2;
            SoundSystem.Instance.PlayMusic("M_Gameplay_2");
        }
        else
        {
            _chaosImage.sprite = _imageLevel3;
            SoundSystem.Instance.PlayMusic("M_Gameplay_3");
        }
    }
}