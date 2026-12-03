using System;
using UnityEngine;

[System.Serializable]
public class SerializeTuple<I1, I2>
{
    [SerializeField] I1 _item1;
    [SerializeField] I2 _item2;
    public I1 Item1 => _item1;
    public I2 Item2 => _item2;

    public void SetItem1(I1 value) => _item1 = value;
    public void SetItem2(I2 value) => _item2 = value;


    public SerializeTuple(I1 item1, I2 item2)
    {
        _item1 = item1;
        _item2 = item2;
    }
}
