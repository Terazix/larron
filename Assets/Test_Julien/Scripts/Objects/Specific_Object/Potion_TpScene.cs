using System.Collections;
using UnityEngine;

public class Potion_TpScene : Object_SpecialEffect
{
    [Header("Teleport Potion Settings")]
    [SerializeField] private GameObject _effectPrefab;
    [SerializeField] private float _delayBeforeSceneChange = 3f;
    [SerializeField] private string _sceneToLoad;

    private bool _hasBeenTriggered = false;

    public override void OnBroken()
    {
        if (_hasBeenTriggered)
        {
            return;
        }

        _hasBeenTriggered = true;

        if (_effectPrefab != null)
        {
            Instantiate(_effectPrefab, transform.position, Quaternion.identity);
        }

        AllSuccess.Instance?.AddCounter(EnumSuccess.HOUDINI);

        StartCoroutine(ChangeSceneAfterDelay());
    }

    private IEnumerator ChangeSceneAfterDelay()
    {
        yield return new WaitForSeconds(_delayBeforeSceneChange);

        if (string.IsNullOrWhiteSpace(_sceneToLoad))
        {
            Debug.LogWarning("[Potion_TpScene] Scene name is empty.");
            yield break;
        }

        if (SceneManager.Instance == null)
        {
            Debug.LogWarning("[Potion_TpScene] SceneManager.Instance is null.");
            yield break;
        }

        SceneManager.Instance.LoadByName(_sceneToLoad);
    }
}