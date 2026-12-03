using UnityEngine;

public class AnimatorController : MonoBehaviour
{
    [SerializeField] private Animator _panelAnimator;

    public Animator PanelAnimator
    {
        get => _panelAnimator;
        set => _panelAnimator = value;
    }

    public void SetBoolTrue(string boolName)
    {
        if (_panelAnimator != null)
        {
            _panelAnimator.SetBool(boolName, true);
        }
        else
        {
            Debug.LogWarning("PanelAnimator n'est pas assigné !");
        }
    }

    public void SetBoolFalse(string boolName)
    {
        if (_panelAnimator != null)
        {
            _panelAnimator.SetBool(boolName, false);
        }
        else
        {
            Debug.LogWarning("PanelAnimator n'est pas assigné !");
        }
    }
}