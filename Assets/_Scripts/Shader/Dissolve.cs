using System.Collections;
using UnityEngine;

public class Dissolve : MonoBehaviour
{
    [SerializeField] MeshRenderer _meshRenderer;
    MaterialPropertyBlock _materialPropertyBlock;

    public MeshRenderer MeshRenderer => _meshRenderer;
    public MaterialPropertyBlock MaterialPropertyBlock => _materialPropertyBlock;

    float _dissolveValueOn = -0.1f;
    float _dissolveValueOff = 1.2f;
    float _dissolveDuration = 1.0f;

    public float DissolveDuration => _dissolveDuration;

    private void Awake()
    {
        _materialPropertyBlock = new MaterialPropertyBlock();
        _materialPropertyBlock.SetFloat("_Dissolve", _dissolveValueOff);
    }

    public void InstanteDissolve()
    {
        Debug.Log("INSTANTE_DISSOLVE");
        _materialPropertyBlock.SetFloat("_Dissolve", _dissolveValueOn);
        //_meshRenderer.SetPropertyBlock(_materialPropertyBlock);
        _meshRenderer.material.SetFloat("_Dissolve", _dissolveValueOn);
    }

    public void DissolveObject()
    {
        StopAllCoroutines();
        StartCoroutine(ScaleSphere(_dissolveValueOn));
    }

    public void UnDissolveObject()
    {
        StopAllCoroutines();    
        StartCoroutine(ScaleSphere(_dissolveValueOff));
    }

    IEnumerator ScaleSphere(float targetScale)
    {
        TimeSystem ts = new TimeSystem();
        ts.StartTimer(_dissolveDuration);

        float startValue = _materialPropertyBlock.GetFloat("_Dissolve");
        while (!ts.HaveCompletedTimer())
        {
            float newScale = Mathf.Lerp(startValue, targetScale, ts.GetPercent());

            _materialPropertyBlock.SetFloat("_Dissolve", newScale);
            _meshRenderer.SetPropertyBlock(_materialPropertyBlock);
            yield return null;
        }

        _materialPropertyBlock.SetFloat("_Dissolve", targetScale);
        _meshRenderer.SetPropertyBlock(_materialPropertyBlock);
        yield return null;

    }
}
