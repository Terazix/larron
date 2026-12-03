// TODO remove script

using UnityEngine;

public enum ObjectWeightType
{
    Light,
    Heavy
}

public class ObjectCharacteristics : MonoBehaviour
{
    [SerializeField] private string _objectName = "Object Name";
    [SerializeField] private ObjectWeightType _weightType = ObjectWeightType.Light;
    [SerializeField] private bool _isClimbable = false;
    [SerializeField] private bool _isPortable = false;
    [SerializeField] private bool _isMovable = false;
    [SerializeField] private bool _isBreakable = false;
    [SerializeField] private bool _isTrap = false;
    [SerializeField] private bool _isSharp = false;

    public string GetObjectName()
    {
        return _objectName;
    }

    public void SetObjectName(string objectName)
    {
        _objectName = objectName;
    }

    public ObjectWeightType GetWeightType()
    {
        return _weightType;
    }

    public void SetWeightType(ObjectWeightType weightType)
    {
        _weightType = weightType;
    }

    public bool GetIsClimbable()
    {
        return _isClimbable;
    }

    public void SetIsClimbable(bool isClimbable)
    {
        _isClimbable = isClimbable;
    }

    public bool GetIsPortable()
    {
        return _isPortable;
    }

    public void SetIsPortable(bool isPortable)
    {
        _isPortable = isPortable;
    }

    public bool GetIsMovable()
    {
        return _isMovable;
    }

    public void SetIsMovable(bool isMovable)
    {
        _isMovable = isMovable;
    }

    public bool GetIsBreakable()
    {
        return _isBreakable;
    }

    public void SetIsBreakable(bool isBreakable)
    {
        _isBreakable = isBreakable;
    }

    public bool GetIsTrap()
    {
        return _isTrap;
    }

    public void SetIsTrap(bool isTrap)
    {
        _isTrap = isTrap;
    }

    public bool GetIsSharp()
    {
        return _isSharp;
    }

    public void SetIsSharp(bool isSharp)
    {
        _isSharp = isSharp;
    }
}