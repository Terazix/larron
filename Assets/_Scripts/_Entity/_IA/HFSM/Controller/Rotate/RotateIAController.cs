using UnityEngine;

public class RotateIAController : MonoBehaviour
{
    [SerializeField] protected float _startRotationY = 0;
    [SerializeField] protected float _startRotationHeadY = 0;
    protected float _speedRotation = 120f;
    protected int _direction = 1;

    [SerializeField] protected float currentY = 0;
    [SerializeField] protected float dtAngle = 0;

    [SerializeField] protected IABrain _brain;

    Vector3 _dir;

    public float StartRotationY
    {
        set => _startRotationY = value;
    }

    public float CurrentY
    {
        set => currentY = value;
    }

    public float DtAngle => Mathf.Abs(dtAngle);

    public int Direction
    {
        set => _direction = value;
    }
    public void SetDtAngle(float current)
    {
        dtAngle = Mathf.DeltaAngle(current, currentY);
    }

    public void SetDirection(int direction)
    {
        _direction = direction;
    }


    public void Init()
    {
        _startRotationY = _brain.Agent.transform.eulerAngles.y;
        SetDtAngle(_startRotationY);
    }

    public void CalculCurrentAngle(float target)
    {
        currentY = _brain.Agent.transform.eulerAngles.y;
        SetDtAngle(target);
    }

    public void InitCurrentAngle()
    {
        currentY = _brain.Agent.transform.eulerAngles.y;
        SetDtAngle(_startRotationY);
    }

    public void InitCurrentAngleHead()
    {
        currentY = _brain.Head.eulerAngles.y;
        SetDtAngle(_startRotationHeadY);

    }

    public void RotateTo(Vector3 target)
    {
        if (target == Vector3.zero) return;

        Vector3 agentForward = _brain.Agent.transform.forward;
        Vector3 targetForward = target;

        agentForward.y = 0f;
        targetForward.y = 0f;

        dtAngle = Vector3.SignedAngle(agentForward, targetForward, Vector3.up);

        float sign = Mathf.Sign(dtAngle);
        _direction = (int)sign;
    }

    public void RotateElement(Transform element)
    {
        element.Rotate(0f, _direction * _speedRotation * Time.deltaTime, 0f);
    }
}