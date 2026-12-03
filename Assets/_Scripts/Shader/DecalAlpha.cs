using UnityEngine;
using UnityEngine.Rendering.Universal;

public class DecalAlpha : MonoBehaviour
{
    [SerializeField] DecalProjector _projector;

    [SerializeField] float _alphaDecal = 0.8f;

    public void SpreadDecal()
    {
        _projector.material.SetFloat("_Alpha", _alphaDecal);
    }
}
