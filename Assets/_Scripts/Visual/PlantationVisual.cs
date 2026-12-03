using System.Collections.Generic;
using UnityEngine;

public class PlantationVisual : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Plantation _plantation;
    [SerializeField] private Renderer _fieldRenderer;

    [Header("Field Color")]
    [SerializeField] private Color _wateredColor = Color.blue;

    [Header("Wheat")]
    [SerializeField] private GameObject _wheatCubePrefab;
    [SerializeField] private Transform _wheatSpawnPoint;
    [SerializeField] private int _wheatCount = 6;
    [SerializeField] private float _wheatSpreadRadius = 0.3f;
    [SerializeField] private float _maxWheatHeight = 0.8f;
    [SerializeField] private float _wheatThickness = 0.08f;

    private List<GameObject> _wheatStalks = new();
    private Material _fieldMaterial;
    private Color _originalColor;
    private Texture _lastAppliedTexture = null;

    private void Awake()
    {
        if (_fieldRenderer != null)
        {
            _fieldMaterial = _fieldRenderer.material;
            _originalColor = _fieldMaterial.color;
        }
    }

    private void OnEnable()
    {
        Plantation.OnStateChanged += HandleStateChanged;
        Plantation.OnPlantationDestroyed += HandlePlantationDestroyed;
    }

    private void OnDisable()
    {
        Plantation.OnStateChanged -= HandleStateChanged;
        Plantation.OnPlantationDestroyed -= HandlePlantationDestroyed;
    }

    private void Update()
    {
        UpdateWheatGrowth();
    }

    private void HandleStateChanged(Plantation plantation)
    {
        if (plantation != _plantation) return;

        PlantationState state = _plantation.GetCurrentState();

        UpdateFieldColor(state);

        if (state == PlantationState.Watered)
        {
            SpawnWheatStalks();
        }
        else if (state == PlantationState.Ready)
        {
            ApplyWheatTexture(_plantation.GetWheatTexture());
        }
        else if (state == PlantationState.Empty)
        {
            DestroyWheatStalks();
        }
    }

    private void HandlePlantationDestroyed(Plantation plantation)
    {
        if (plantation != _plantation) return;

        if (_wheatStalks.Count > 0)
        {
            RansackWheatStalks();
        }
    }

    private void UpdateFieldColor(PlantationState state)
    {
        if (_fieldMaterial == null) return;

        if (state == PlantationState.Watered)
        {
            _fieldMaterial.color = _wateredColor;
        }
        else
        {
            _fieldMaterial.color = _originalColor;
        }
    }

    private void SpawnWheatStalks()
    {
        DestroyWheatStalks();

        if (_wheatCubePrefab == null) return;

        Vector3 center = _wheatSpawnPoint != null ? _wheatSpawnPoint.position : transform.position;

        for (int i = 0; i < _wheatCount; i++)
        {
            float offsetX = Random.Range(-_wheatSpreadRadius, _wheatSpreadRadius);
            float offsetZ = Random.Range(-_wheatSpreadRadius, _wheatSpreadRadius);
            Vector3 spawnPosition = center + new Vector3(offsetX, 0f, offsetZ);

            GameObject stalk = Instantiate(_wheatCubePrefab, spawnPosition, Quaternion.identity, transform);
            stalk.transform.localScale = new Vector3(_wheatThickness, 0f, _wheatThickness);
            _wheatStalks.Add(stalk);
        }

        _lastAppliedTexture = null;
        ApplyWheatTexture(_plantation.GetShootTexture());
    }

    private void UpdateWheatGrowth()
    {
        if (_wheatStalks.Count == 0) return;
        if (_plantation.GetCurrentState() != PlantationState.Watered) return;

        float growDuration = _plantation.GetGrowDuration();
        if (growDuration <= 0f) return;

        float progress = _plantation.GetGrowTimer() / growDuration;
        float height = Mathf.Lerp(0f, _maxWheatHeight, progress);

        if (progress >= 0.5f)
        {
            Texture target = _plantation.GetLittleWheatTexture();
            if (target != null && target != _lastAppliedTexture)
            {
                ApplyWheatTexture(target);
            }
        }

        foreach (GameObject stalk in _wheatStalks)
        {
            if (stalk == null) continue;
            stalk.transform.localScale = new Vector3(_wheatThickness, height, _wheatThickness);

            Vector3 position = stalk.transform.position;
            position.y = (_wheatSpawnPoint != null ? _wheatSpawnPoint.position.y : transform.position.y) + height / 2f;
            stalk.transform.position = position;
        }
    }

    private void ApplyWheatTexture(Texture texture)
    {
        if (texture == null) return;
        if (_wheatStalks.Count == 0) return;

        foreach (GameObject stalk in _wheatStalks)
        {
            if (stalk == null) continue;

            Renderer r = stalk.GetComponent<Renderer>();
            if (r == null)
                r = stalk.GetComponentInChildren<Renderer>();

            if (r == null) continue;


            r.material.mainTexture = texture;

            // Set explicit shader properties as a safety net
            if (r.material.HasProperty("_BaseMap"))
                r.material.SetTexture("_BaseMap", texture);
            if (r.material.HasProperty("_MainTex"))
                r.material.SetTexture("_MainTex", texture);
        }

        _lastAppliedTexture = texture;
    }

    private void DestroyWheatStalks()
    {
        foreach (GameObject stalk in _wheatStalks)
        {
            if (stalk != null) Destroy(stalk);
        }
        _wheatStalks.Clear();
    }

    private void RansackWheatStalks()
    {
        int halfCount = _wheatStalks.Count / 2;
        Vector3 center = _wheatSpawnPoint != null ? _wheatSpawnPoint.position : transform.position;
        float groundY = center.y - (_maxWheatHeight / 2f);

        for (int i = 0; i < _wheatStalks.Count; i++)
        {
            GameObject stalk = _wheatStalks[i];
            if (stalk == null) continue;

            stalk.transform.SetParent(null);

            if (i < halfCount)
            {
                // First: stays standing on the field, destroyed after 3seconde
                Destroy(stalk, 3f);
            }
            else
            {
                // Second: falls flat on the ground around the field
                float scatterX = Random.Range(-_wheatSpreadRadius * 2f, _wheatSpreadRadius * 2f);
                float scatterZ = Random.Range(-_wheatSpreadRadius * 2f, _wheatSpreadRadius * 2f);
                Vector3 groundPosition = center + new Vector3(scatterX, groundY, scatterZ);

                stalk.transform.position = groundPosition;

                // Rotate 90 degrees to lie flat on the Ground
                float randomRotationY = Random.Range(0f, 360f);
                stalk.transform.rotation = Quaternion.Euler(90f, randomRotationY, 0f);

                Destroy(stalk, 3f);
            }
        }

        _wheatStalks.Clear();
    }

    private void OnDestroy()
    {
        if (_fieldMaterial != null)
        {
            Destroy(_fieldMaterial);
        }
    }
}
