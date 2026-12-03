using System.Collections;
using UnityEngine;
using UnityEngine.UI;


public class MimiqueDisplay : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image _image;
    [SerializeField] private MimiqueLibrary _library;

    private Coroutine _currentRoutine;

    public bool IsPlayingMimique => _currentRoutine != null;

    private void Awake()
    {
        if (_image != null)
            _image.enabled = false;
    }

    public void PlayMimique(MimiqueType type)
    {
        if (type == MimiqueType.None)
        {
            StopMimique();
            return;
        }

        MimiqueData data = _library != null ? _library.Get(type) : null;

        if (data == null)
        {
            Debug.LogWarning($"MimiqueDisplay: No MimiqueData found for type {type} in library.");
            return;
        }

        PlayInternal(data, data.Duration);
    }

    public void PlayMimique(MimiqueType type, float duration)
    {
        if (type == MimiqueType.None)
        {
            StopMimique();
            return;
        }

        MimiqueData data = _library != null ? _library.Get(type) : null;

        if (data == null)
        {
            Debug.LogWarning($"MimiqueDisplay: No MimiqueData found for type {type} in library.");
            return;
        }

        PlayInternal(data, duration);
    }

    public void StopMimique()
    {
        if (_currentRoutine != null)
        {
            StopCoroutine(_currentRoutine);
            _currentRoutine = null;
        }

        if (_image != null)
            _image.enabled = false;
    }

    private void PlayInternal(MimiqueData data, float duration)
    {
        if (_currentRoutine != null)
            StopCoroutine(_currentRoutine);

        _currentRoutine = StartCoroutine(AnimateRoutine(data, duration));
    }

    private IEnumerator AnimateRoutine(MimiqueData data, float duration)
    {
        Sprite[] frames = data.Frames;

        if (frames == null || frames.Length == 0 || _image == null)
        {
            _currentRoutine = null;
            yield break;
        }

        _image.enabled = true;

        float frameDelay = 1f / Mathf.Max(0.1f, data.FrameRate);
        float elapsed = 0f;
        int frameIndex = 0;

        while (elapsed < duration)
        {
            _image.sprite = frames[frameIndex];

            yield return new WaitForSeconds(frameDelay);
            elapsed += frameDelay;

            frameIndex++;

            if (frameIndex >= frames.Length)
            {
                if (data.Loop)
                    frameIndex = 0;
                else
                    frameIndex = frames.Length - 1;
            }
        }

        _image.enabled = false;

        _currentRoutine = null;
    }
}
