using UnityEngine;
public enum Look_Around
{
    Left,
    Right,
    Center
}


public class RotateGardeController : RotateIAController
{
    [SerializeField] protected Look_Around _lookAround = Look_Around.Left;

    public Look_Around LookAround
    {
        get => _lookAround;
    }

    public void SetLookAround(Look_Around lookAround)
    {
        _lookAround = lookAround;
    }

    public void Init(int direction = 1, Look_Around look = Look_Around.Left)
    {
        _startRotationY = _brain.Agent.transform.eulerAngles.y;
        SetDirection(direction, look);
    }

    public void SetDirection(int direction, Look_Around look)
    {
        _direction = direction;
        _lookAround = look;
    }


    // a suppr si RotateTo fonction avec Garde
    public float GetAngleOfRotationNextDestination(Vector2 destination, Vector2 destinationOffset = new Vector2())
    {
        Vector2 S = new Vector2(_brain.Agent.transform.position.x, _brain.Agent.transform.position.z);
        Vector2 TMP = new Vector2(_brain.Agent.transform.position.x, _brain.Agent.transform.position.z) + new Vector2(_brain.Agent.transform.forward.x, _brain.Agent.transform.forward.z) * 5;

        Vector2 F = new Vector2(destination.x + destinationOffset.x, destination.y + destinationOffset.y);

        Vector2 U = TMP - S;
        Vector2 V = F - S;

        float UNorm = Mathf.Sqrt((Mathf.Pow(U.x, 2) + Mathf.Pow(U.y, 2)));
        float VNorm = Mathf.Sqrt((Mathf.Pow(V.x, 2) + Mathf.Pow(V.y, 2)));

        float div = UNorm * VNorm;

        float result = ((U.x * V.x) + (U.y * V.y)) / div;

        return Mathf.Acos(result) * Mathf.Rad2Deg;
    }
}
