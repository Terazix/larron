using UnityEngine;

public class Enclume : Machine
{
    [Header("Enclume")]
    [SerializeField] private Vector2Int _animStep;

    private int _currentStep;

    public int AnimStep => _currentStep;

    private void Awake()
    {
        ResetStep();
    }

    public void ResetStep()
    {
        _currentStep = Random.Range(_animStep.x, _animStep.y);
    }

    public void RemoveStep()
    {
        _currentStep--;
    }

    public void UseStep(ForgeronBrain forgeron)
    {
        RemoveStep();

        if (_currentStep <= 0)
        {
            SetMachineIsUse(true);
            forgeron.ActivePnjAnimator();
        }
        else
            forgeron.ForgeronAnimatorControler.ActiveParameters("Enclume");
    }
}
