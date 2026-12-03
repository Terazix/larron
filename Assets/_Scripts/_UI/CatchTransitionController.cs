using UnityEngine;

public class CatchTransitionController : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private string _jailSceneName = "Jail";
    [SerializeField] private float _fadeDuration = 1.0f;

    private GardeBrain[] _guards;
    private bool _isFading = false;

    private void Start()
    {
        _guards = Object.FindObjectsByType<GardeBrain>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
    }

    private void Update()
    {
        if (_guards == null || _guards.Length == 0) return;

        bool isInCatchRange = false;
        bool hasFinishedCatch = false;

        foreach (var guard in _guards)
        {
            if (guard.IsLarronInCatchRange()) isInCatchRange = true;
            if (guard.HasCaughtLarron) hasFinishedCatch = true;
        }

        if (isInCatchRange && !_isFading && !hasFinishedCatch)
        {
            _isFading = true;
            ScreenFader.Instance?.FadeTo(1f, _fadeDuration);
        }
        else if (!isInCatchRange && _isFading && !hasFinishedCatch)
        {
            _isFading = false;
            ScreenFader.Instance?.FadeTo(0f, 0.3f);
        }
        else if (hasFinishedCatch)
        {
            SendToJail();
        }
    }

    private void SendToJail()
    {
        this.enabled = false;
        SceneManager.Instance?.LoadByName(_jailSceneName);
    }

    //TEST  BOUTON UI
    public void DebugForceFadeBlack() => ScreenFader.Instance?.FadeTo(1f, _fadeDuration);
    public void DebugForceFadeClear() => ScreenFader.Instance?.FadeTo(0f, _fadeDuration);
}