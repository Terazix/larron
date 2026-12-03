using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class StateMaterialBinding
{
    [SerializeField] private string _modeName;
    [SerializeField] private string _stateName;
    [SerializeField] private Material _material;

    public string ModeName => _modeName;
    public string StateName => _stateName;
    public Material Material => _material;

    public bool Matches(string modeName, string stateName)
    {
        bool modeOk = string.IsNullOrEmpty(_modeName) || string.Equals(_modeName, modeName, StringComparison.Ordinal);
        bool stateOk = string.IsNullOrEmpty(_stateName) || string.Equals(_stateName, stateName, StringComparison.Ordinal);
        return modeOk && stateOk;
    }

    public int Score()
    {
        int score = 0;
        if (!string.IsNullOrEmpty(_modeName)) score += 2;
        if (!string.IsNullOrEmpty(_stateName)) score += 2;
        return score;
    }
}

public class ChnageMaterial : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private IABrain _brain;
    private readonly List<Renderer> _renderers = new();

    [Header("Material")]
    [SerializeField] private Material _defaultMaterial;

    [Header("State Mapping")]
    [SerializeField] private List<StateMaterialBinding> _bindings = new();

    private Material[][] _originalMaterials;
    private string _lastModeName;
    private string _lastStateName;
    private Material _lastApplied;
    private bool _hasAppliedAtLeastOnce;
    private bool _hasInitializedAtStart;

    private void Awake()
    {
        ResolveBrainReference();

        if (_renderers.Count == 0)
            _renderers.AddRange(GetComponentsInChildren<Renderer>(true));

        CacheOriginalMaterials();
    }

    private void Start()
    {
        _hasInitializedAtStart = true;
        ForceRefresh();
    }

    private void Update()
    {
        if (!_hasInitializedAtStart) return;
        RefreshIfStateChanged();
    }

    private void ResolveBrainReference()
    {
        if (_brain != null) return;

        _brain = GetComponent<IABrain>();
        if (_brain != null) return;

        _brain = GetComponentInParent<IABrain>();
        if (_brain != null) return;

        _brain = GetComponentInChildren<IABrain>();
    }

    private void CacheOriginalMaterials()
    {
        _originalMaterials = new Material[_renderers.Count][];

        for (int i = 0; i < _renderers.Count; i++)
        {
            Renderer rendererRef = _renderers[i];
            if (rendererRef == null)
            {
                _originalMaterials[i] = Array.Empty<Material>();
                continue;
            }

            _originalMaterials[i] = rendererRef.sharedMaterials;
        }
    }

    private void RefreshIfStateChanged()
    {
        if (_brain == null) return;

        string modeName = _brain.CurrentMode?.GetType().Name;
        string stateName = _brain.CurrentMode?.CurrentState?.GetType().Name;

        if (_hasAppliedAtLeastOnce &&
            string.Equals(modeName, _lastModeName, StringComparison.Ordinal) &&
            string.Equals(stateName, _lastStateName, StringComparison.Ordinal))
            return;

        _lastModeName = modeName;
        _lastStateName = stateName;

        ApplyResolvedMaterial(modeName, stateName);
    }
    
    public void ForceRefresh()
    {
        _lastModeName = null;
        _lastStateName = null;
        _lastApplied = null;
        _hasAppliedAtLeastOnce = false;
        RefreshIfStateChanged();
    }

    private void ApplyResolvedMaterial(string modeName, string stateName)
    {
        Material target = ResolveMaterial(modeName, stateName);
        if (_hasAppliedAtLeastOnce && target == _lastApplied) return;

        _lastApplied = target;
        _hasAppliedAtLeastOnce = true;

        if (target == null) return;

        ApplyMaterialToRenderers(target);
    }

    private Material ResolveMaterial(string modeName, string stateName)
    {
        StateMaterialBinding best = null;
        int bestScore = -1;

        for (int i = 0; i < _bindings.Count; i++)
        {
            StateMaterialBinding binding = _bindings[i];
            if (binding == null) continue;
            if (binding.Material == null) continue;
            if (!binding.Matches(modeName, stateName)) continue;

            int score = binding.Score();
            if (score > bestScore)
            {
                bestScore = score;
                best = binding;
            }
        }

        if (best != null)
            return best.Material;

        if (_defaultMaterial != null)
            return _defaultMaterial;

        return GetOriginalReferenceMaterial();
    }

    private Material GetOriginalReferenceMaterial()
    {
        if (_originalMaterials == null || _originalMaterials.Length == 0)
            return null;

        for (int i = 0; i < _originalMaterials.Length; i++)
        {
            Material[] materials = _originalMaterials[i];
            if (materials == null || materials.Length == 0) continue;

            return materials[0];
        }

        return null;
    }

    private void ApplyMaterialToRenderers(Material target)
    {

        for (int i = 0; i < _renderers.Count; i++)
        {
            Renderer rendererRef = _renderers[i];
            if (rendererRef == null) continue;

            Material[] materials = rendererRef.sharedMaterials;

            if (materials == null || materials.Length == 0)
                continue;

            for (int m = 0; m < materials.Length; m++)
                materials[m] = target;

            rendererRef.sharedMaterials = materials;
        }
    }
}
