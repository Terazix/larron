using UnityEngine;

public class PaysanVisual : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PaysanBrain _paysanBrain;
    [SerializeField] private Renderer _paysanRenderer;

    [Header("Colors")]
    [SerializeField] private Color _actionColor = Color.red;

    private Material _paysanMaterial;
    private Color _originalColor;

    private void Awake()
    {
        if (_paysanRenderer != null)
        {
            _paysanMaterial = _paysanRenderer.material;
            _originalColor = _paysanMaterial.color;
        }
    }

    private void Update()
    {
        if (_paysanBrain == null) return;
        if (_paysanMaterial == null) return;

        if (_paysanBrain.GetIsPerformingAction())
        {
            _paysanMaterial.color = _actionColor;
        }
        else
        {
            _paysanMaterial.color = _originalColor;
        }
    }

    private void OnDestroy()
    {
        if (_paysanMaterial != null)
        {
            Destroy(_paysanMaterial);
        }
    }
}
