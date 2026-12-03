using UnityEngine;

public class Painting : MonoBehaviour
{
    [SerializeField] Dissolve _dissolve;
    [SerializeField] Texture2D _texture;

    public Dissolve Dissolve => _dissolve;

    private void Awake()
    {
        //_dissolve.MaterialPropertyBlock.SetTexture("_BaseMap", _texture);
        _dissolve.MeshRenderer.material.SetTexture("_BaseMap", _texture);
        _dissolve.MeshRenderer.material.SetFloat("_Dissolve", -0.1f);
        _dissolve.InstanteDissolve();
    }

}
