using UnityEngine;
using UnityEngine.UI;

public class RopeEffect : MonoBehaviour
{
    [SerializeField] private Scrollbar _mainScrollbar;
    [SerializeField] private RawImage _ropePattern;
    [SerializeField] private float _scrollSpeed = 5f;

    public Scrollbar MainScrollbar
    {
        get => _mainScrollbar;
        set => _mainScrollbar = value;
    }

    public RawImage RopePattern
    {
        get => _ropePattern;
        set => _ropePattern = value;
    }

    public float ScrollSpeed
    {
        get => _scrollSpeed;
        set => _scrollSpeed = value;
    }

    private void Start()
    {
        if (_mainScrollbar != null)
        {
            _mainScrollbar.onValueChanged.AddListener(UpdateRopeTexture);
        }
    }

    private void UpdateRopeTexture(float value)
    {
        Rect currentRect = _ropePattern.uvRect;
        float yOffset = value * _scrollSpeed;

        currentRect.y = yOffset;
        _ropePattern.uvRect = currentRect;
    }
}