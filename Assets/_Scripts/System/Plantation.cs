using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

public enum PlantationState
{
    Empty,      // No seed, the field is empty
    Planted,    // Seed planted, not growing yet
    Watered,    // Watered, growing counter in progress
    Ready       // Growth is finished, the farmer can harvest
}

public enum ToolType
{
    None,
    WateringCan,
    Rake
}

public class Plantation : MonoBehaviour
{
    [SerializeField] private PlantationState _currentState = PlantationState.Empty;
    [SerializeField] private Transform _workPosition;
    [SerializeField] private float _growTimeMin = 5f;
    [SerializeField] private float _growTimeMax = 10f;
    [SerializeField] private float _actionDuration = 1f;

    [Header("Ble Texture")]
    [SerializeField] private Transform transformWheat;
    [SerializeField] private Rigidbody _wheatFusion;
    [SerializeField] private Texture _shoot;
    [SerializeField] private Texture _littleWheat;
    [SerializeField] private Texture _wheat;
    [SerializeField] private List<Renderer> _wheats = new();

    [SerializeField] VisualEffect _effect;

    private float _growTimer = 0f;
    private float _growDuration = 0f;
    private float _actionTimer = 0f;
    private bool _isActionInProgress = false;
    private PlantationState _pendingState;

    public static event Action<Plantation> OnPlantationDestroyed;
    public static event Action<Plantation> OnStateChanged;
    public static event Action<Plantation> OnWheatDropped;

    public PlantationState GetCurrentState() { return _currentState; }
    public Vector3 GetWorkPosition() { return _workPosition != null ? _workPosition.position : transform.position; }
    public bool GetIsActionInProgress() { return _isActionInProgress; }
    public float GetGrowTimer() { return _growTimer; }
    public float GetGrowDuration() { return _growDuration; }

    public Texture GetShootTexture() { return _shoot; }
    public Texture GetLittleWheatTexture() { return _littleWheat; }
    public Texture GetWheatTexture() { return _wheat; }

    private void Awake()
    {

        if (_wheats.Count == 0)
        {
            Renderer[] childRenderers = GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < childRenderers.Length; i++)
            {
                string lowerName = childRenderers[i].gameObject.name.ToLower();
                if (lowerName.Contains("p_blé") || lowerName.Contains("p_ble") || lowerName.Contains("wheat"))
                {
                    _wheats.Add(childRenderers[i]);
                }
            }
        }

        UpdateWheatVisual(_currentState);
    }

    private void Update()
    {
        UpdateGrowth();
        UpdateAction();
    }

    private void UpdateGrowth()
    {
        if (_currentState != PlantationState.Watered) return;

        _growTimer += Time.deltaTime;

        if (_growTimer >= _growDuration)
        {
            SetState(PlantationState.Ready);
            _growTimer = 0f;
        }
    }

    private void UpdateAction()
    {
        if (_isActionInProgress == false) return;

        _actionTimer += Time.deltaTime;

        if (_actionTimer >= _actionDuration)
        {
            _isActionInProgress = false;
            _actionTimer = 0f;
            SetState(_pendingState);
        }
    }

    private void SetState(PlantationState newState)
    {
        _currentState = newState;
        OnStateChanged?.Invoke(this);

        UpdateWheatVisual(newState);
    }


    private void UpdateWheatVisual(PlantationState state)
    {
        switch (state)
        {
            case PlantationState.Empty:
                SetWheatsActive(false);
                break;

            case PlantationState.Planted:
                SetWheatsActive(true);
                ChangeWheats(_shoot);
                break;

            case PlantationState.Watered:
                SetWheatsActive(true);
                ChangeWheats(_littleWheat);
                break;

            case PlantationState.Ready:
                SetWheatsActive(true);
                ChangeWheats(_wheat);
                break;
        }
    }

    private void SetWheatsActive(bool value)
    {
        foreach (Renderer item in _wheats)
        {
            if (item != null)
                item.gameObject.SetActive(value);
        }
    }

    public ToolType GetRequiredTool()
    {
        switch (_currentState)
        {
            case PlantationState.Empty:
                return ToolType.Rake;
            case PlantationState.Planted:
                return ToolType.WateringCan;
            default:
                return ToolType.None;
        }
    }

    public void Plant()
    {
        if (_currentState != PlantationState.Empty) return;
        if (_isActionInProgress) return;

        _isActionInProgress = true;
        _actionTimer = 0f;
        _pendingState = PlantationState.Planted;

        ActiveWheats(true);
    }

    public void Water()
    {
        if (_currentState != PlantationState.Planted) return;
        if (_isActionInProgress) return;

        _isActionInProgress = true;
        _actionTimer = 0f;
        _pendingState = PlantationState.Watered;
        _growDuration = UnityEngine.Random.Range(_growTimeMin, _growTimeMax);
        _growTimer = 0f;
    }

    public void Harvest()
    {
        if (_currentState != PlantationState.Ready) return;
        if (_isActionInProgress) return;

        _isActionInProgress = true;
        _actionTimer = 0f;
        _pendingState = PlantationState.Empty;
    }

    public void Ransack()
    {
        if (_currentState == PlantationState.Empty) return;

        bool wasGrowing = _currentState == PlantationState.Watered;

        OnPlantationDestroyed?.Invoke(this);

        if (wasGrowing)
        {
            OnWheatDropped?.Invoke(this);
        }
        else if (_currentState == PlantationState.Ready)
        {
            Rigidbody rb =  Instantiate(_wheatFusion, transformWheat);
            Instantiate(_effect, transformWheat);
            AllSuccess.Instance.AddCounter(EnumSuccess.DEBROUSSAILLEUR);
            rb.transform.SetParent(null);
        }

        SetState(PlantationState.Empty);
        _growTimer = 0f;
        _isActionInProgress = false;
        _actionTimer = 0f;
    }

    private void ActiveWheats(bool value)
    {
        foreach (var item in _wheats)
        {
            if (item == null) continue;

            ApplyTextureToRenderer(item, _shoot);
            item.gameObject.SetActive(value);
        }
    }

    private void ChangeWheats(Texture txt)
    {
        if (txt == null) return;

        foreach (var item in _wheats)
        {
            if (item == null) continue;

            ApplyTextureToRenderer(item, txt);
        }
    }


    private void ApplyTextureToRenderer(Renderer renderer, Texture texture)
    {
        if (renderer == null || texture == null) return;

        Material mat = renderer.material;

        mat.mainTexture = texture;

        if (mat.HasProperty("_BaseMap"))
            mat.SetTexture("_BaseMap", texture);

        if (mat.HasProperty("_MainTex"))
            mat.SetTexture("_MainTex", texture);
    }
}
