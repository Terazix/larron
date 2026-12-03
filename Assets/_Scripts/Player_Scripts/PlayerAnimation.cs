using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] private Animator animations;
    [SerializeField] private AnimEvent animEvent;

    public AnimEvent AnimEvent { get => animEvent; }
    public bool AnimFinished { get => animations; }

    public void SetBaseAnimsWeight(float amount)
    {
        animations.SetLayerWeight(0, amount);
    }

    public bool Moving { 
        get => animations.GetBool("Moving");
        set => animations.SetBool("Moving", value);
    }

    public bool Running { 
        get => animations.GetBool("Running");
        set => animations.SetBool("Running", value);
    }

    public void AnimateHold(HoldType type, bool isActivated)
    {
        switch (type)
        {
            case HoldType.Light:
                LightItem = isActivated;
                break;
            case HoldType.Heavy:
                HeavyItem = isActivated;
                break;
            case HoldType.SuperHeavy:
                MovingItem = isActivated;
                break;
        }
    }

    public void ResetHoldAnim()
    {
        LightItem = false;
        HeavyItem = false;
        MovingItem = false;
    }

    public bool LightItem { 
        get => animations.GetBool("LightItem");
        set => animations.SetBool("LightItem", value);
    }

    public bool HeavyItem { 
        get => animations.GetBool("HeavyItem");
        set => animations.SetBool("HeavyItem", value);
    }

    public bool MovingItem { 
        get => animations.GetBool("MovingItem");
        set => animations.SetBool("MovingItem", value);
    }

    public void Climbing()
    {
        animations.SetTrigger("Climbing");
    }

    public void Spin()
    {
        animations.SetTrigger("Spin");
    }

    public void Throw()
    {
        animations.SetTrigger("Throw");
    }

    public void StopThrow()
    {
        animations.SetTrigger("StopThrow");
    }

    public void ThrowStopBase()
    {
        animations.SetTrigger("ThrowStopBase");
    }

    public void PerfectThrow()
    {
        animations.SetTrigger("PerfectThrow");
    }

    public void FailedThrow()
    {
        animations.SetTrigger("FailedThrow");
    }

    public bool Catched { 
        get => animations.GetBool("Catched");
        set => animations.SetBool("Catched", value);
    }

    public bool Falling { 
        get => animations.GetBool("Falling");
        set => animations.SetBool("Falling", value);
    }
}
