using UnityEngine;

public class MangeurVisual : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MangeurBrain _mangeurBrain;
    [SerializeField] private Renderer _mangeurRenderer;

    [Header("Colors")]
    [SerializeField] private Color _eatColor = Color.red;
    [SerializeField] private Color _reclaimColor = Color.green;

    private Material _mangeurMaterial;
    private Color _originalColor;

    private void Awake()
    {
        if (_mangeurRenderer != null)
        {
            _mangeurMaterial = _mangeurRenderer.material;
            _originalColor = _mangeurMaterial.color;
        }
    }

    private void Update()
    {
        if (_mangeurBrain == null) return;
        if (_mangeurMaterial == null) return;

        if (_mangeurBrain.GetIsPerformingAction() && _mangeurBrain.GetFoodEmpty() == false)
        {
            // Eating → red
            _mangeurMaterial.color = _eatColor;
        }
        else if (_mangeurBrain.GetIsPerformingAction() && _mangeurBrain.GetFoodEmpty())
        {
            // Reclaiming → green
            _mangeurMaterial.color = _reclaimColor;
        }
        else
        {
            // Idle → base color
            _mangeurMaterial.color = _originalColor;
        }
    }

    private void OnDestroy()
    {
        if (_mangeurMaterial != null)
        {
            Destroy(_mangeurMaterial);
        }
    }
}
