using UnityEngine;

public interface IStall<T>
{
    public void PutObj(T t);

    public bool DetectHaveLessElement();

    public T GetFirstEmtpy();
}
