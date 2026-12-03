using System.Collections.Generic;
using UnityEngine;

public class ChronoManager : MonoBehaviour
{
    private class Chrono
    {
        public float Time { get; private set; }

        public void UpdateChrono(float dt)
        {
            Time += dt;
        }   
    }

    Dictionary<ChronoID, Chrono> _chronos = new();

    void Update()
    {
        if (_chronos.Count == 0)
            return;
            
        float dt = Time.deltaTime;
        foreach (var chrono in _chronos)
        {
            chrono.Value.UpdateChrono(dt);
        }
    }

    public ChronoID StartChrono()
    {
        ChronoID chrono = new();

        _chronos.Add(chrono, new Chrono());

        return chrono;
    }

    public float GetCurrentTime(ChronoID chrono)
    {
        return _chronos[chrono].Time;
    }

    public float StopChrono(ChronoID chrono)
    {
        float time = 0;
        try {
            time = _chronos[chrono].Time;
            _chronos.Remove(chrono);
        }
        catch {}
        return time;
    }
}

public class ChronoID {}