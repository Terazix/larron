using UnityEngine;


public class MimiqueController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MimiqueDisplay _display;

    [Header("Cooldown")]
    [SerializeField] private float _sameTypeCooldown = 0.3f;

    private MimiqueType _lastType = MimiqueType.None;
    private float _lastTriggerTime = -999f;

    public MimiqueDisplay Display => _display;

    public void TriggerMimique(MimiqueType type)
    {
        if (_display == null)
        {
            Debug.LogWarning($"MimiqueController on '{gameObject.name}': no MimiqueDisplay assigned.");
            return;
        }

        if (type == _lastType && Time.time - _lastTriggerTime < _sameTypeCooldown)
            return;

        _lastType = type;
        _lastTriggerTime = Time.time;

        _display.PlayMimique(type);
    }

    public void TriggerMimique(MimiqueType type, float duration)
    {
        if (_display == null)
        {
            Debug.LogWarning($"MimiqueController on '{gameObject.name}': no MimiqueDisplay assigned.");
            return;
        }

        _lastType = type;
        _lastTriggerTime = Time.time;

        _display.PlayMimique(type, duration);
    }

    public void StopMimique()
    {
        if (_display != null)
            _display.StopMimique();

        _lastType = MimiqueType.None;
    }
}
