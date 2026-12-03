using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class SerializeDictionary<TKey, TValue>
{
    [SerializeField] List<TKey> key;
    [SerializeField] List<TValue> value;

    public int Count => key.Count;
    public List<TKey> Keys => key;

    public List<TValue> Values => value;

    public TValue this[TKey key]
    {
        get => Values[FindIdxOff(key)];
        set => Values[FindIdxOff(key)] = value;
    }



    public SerializeDictionary() 
    {
        key = new();
        value = new();
    }

    public SerializeDictionary(List<TKey> keys, List<TValue> values) 
    {
        key = keys;
        value = values;
    }

    public void Update(TKey tkey, TValue tvalue)
    {
        Add(tkey, tvalue);
    }

    public void Add(TKey tkey, TValue tvalue)
    {
        if (Keys.Contains(tkey))
        {
            Values[FindIdxOff(tkey)] = tvalue;
            return;
        }


        key.Add(tkey);
        value.Add(tvalue);
    }


    public void RemoveAtKey(TKey key)
    {
        int idx = FindIdxOff(key);

        if (idx < 0) return;

        Keys.RemoveAt(idx);
        Values.RemoveAt(idx);
    }

    public void RemoveEmptyValue()
    {
        for(int i  = Values.Count - 1; i >= 0; i--)
        {
            var v = Values[i];
            bool isEmpty = false;

            if(v == null) isEmpty = true;

            else if (v is string s && string.IsNullOrEmpty(s)) isEmpty = true;

            else if (v is int nb && nb <= 0) isEmpty = true;

            else if(v is System.Collections.ICollection col && col.Count == 0) isEmpty = true;


            if (isEmpty)
            {
                Keys.RemoveAt(i);
                Values.RemoveAt(i);
            }
        }
    }

    int FindIdxOff(TKey key)
    {
        for(int i = 0; i < Keys.Count; i++)
        {
            if (Keys[i].Equals(key))
                return i;
        }

        return -1;
    }
}
