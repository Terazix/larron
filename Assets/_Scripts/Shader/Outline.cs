using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Outline : MonoBehaviour
{
    [SerializeField] List<MeshRenderer> _meshRenderer;
    [SerializeField] List<Renderer> _renderer;

    Material _toonMat;
    [SerializeField] Material _outlineMat;


    private void Start()
    {
        if(_meshRenderer.Count > 0)
            _toonMat = _meshRenderer[0].sharedMaterial;
        else if (_renderer.Count > 0)
            _toonMat = _renderer[0].sharedMaterial;
    }


    public void EnableOutline()
    {
        if (_meshRenderer.Count > 0)
        {
            foreach (var renderer in _meshRenderer)
            {
                renderer.sharedMaterials = new Material[] { _toonMat, _outlineMat };
            }
        }
        else if (_renderer.Count > 0)
        {
            foreach (var renderer in _renderer)
            {
                renderer.sharedMaterials = new Material[] { _toonMat, _outlineMat };
            }
        }
    }


    public void DisableOutline()
    {
        if (_meshRenderer.Count > 0)
        {
            foreach (var renderer in _meshRenderer)
                renderer.sharedMaterials = new Material[] { _toonMat };
        }
        else if (_renderer.Count > 0)
        {
            foreach (var renderer in _renderer)
                renderer.sharedMaterials = new Material[] { _toonMat };
        }
    }
}
