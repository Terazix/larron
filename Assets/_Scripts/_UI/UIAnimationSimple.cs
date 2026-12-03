using UnityEngine;
using UnityEngine.UI;

public class UIAnimationSimple : MonoBehaviour
{
    public Sprite[] frames;
    public float fps = 24f;

    private Image _uiImage;
    private int _index = 0;
    private float _timer = 0f;

    void Start() => _uiImage = GetComponent<Image>();

    public void ChangeFrames(Sprite[] frams) => frames = frams;

    void Update()
    {
        if (frames.Length == 0) return;

        _timer += Time.deltaTime;
        if (_timer >= (1f / fps))
        {
            _timer = 0f;
            _index = (_index + 1) % frames.Length;
            _uiImage.sprite = frames[_index];
        }
    }
}