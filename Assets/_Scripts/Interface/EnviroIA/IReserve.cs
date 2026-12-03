using UnityEngine;

public interface IReserve<T>
{
    public void PutObj(T obj);
    public T TakeRandomObj();
}
