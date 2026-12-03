using System.Collections;
using UnityEngine;

public class Fence : MonoBehaviour
{
    [SerializeField] HingeJoint _rightHinge;
    [SerializeField] HingeJoint _leftHinge;

    [SerializeField] Collider _fenceCollider;

    [SerializeField] Dissolve _rightDissolve;
    [SerializeField] Dissolve _leftDissolve;

    [SerializeField] float _timeBeforeRebuild = 5f;

    private void Start()
    {
        //BreakFence();   
    }

    public void BreakFence()
    {
        Debug.Log("Break Fence");

        _rightHinge.useSpring = false;
        _leftHinge.useSpring = false;

        _fenceCollider.enabled = false;

        ChaosSystem.Instance.CreateChaosPoint(ChaosAction.DestroyCrops, transform);

        StartCoroutine(DelayRebuildFence());
    }
    public void RebuildFence()
    {
        _rightHinge.useSpring = true;
        _leftHinge.useSpring = true;

        _fenceCollider.enabled = true;
    }

    IEnumerator DelayRebuildFence()
    {
        yield return new WaitForSeconds(_timeBeforeRebuild);

        _rightDissolve.DissolveObject();
        _leftDissolve.DissolveObject();

        yield return new WaitForSeconds(_leftDissolve.DissolveDuration);
        RebuildFence();


        _rightDissolve.UnDissolveObject();
        _leftDissolve.UnDissolveObject();
    }
}
