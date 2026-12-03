using System.Collections;
using UnityEngine;

public class ScreenFader : MonoBehaviour
{
    public static ScreenFader Instance { get; private set; }

    [SerializeField] private CanvasGroup _canvasGroup;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void FadeTo(float targetAlpha, float duration)
    {
        StopAllCoroutines();
        StartCoroutine(FadeRoutine(targetAlpha, duration));
    }

    private IEnumerator FadeRoutine(float target, float duration)
    {
        float start = _canvasGroup.alpha;
        float time = 0;

        _canvasGroup.blocksRaycasts = target > 0.1f;

        while (time < duration)
        {
            time += Time.deltaTime;
            _canvasGroup.alpha = Mathf.Lerp(start, target, time / duration);
            yield return null;
        }
        _canvasGroup.alpha = target;
    }
}