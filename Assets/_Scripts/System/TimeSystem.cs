using UnityEngine;

public class TimeSystem
{
    private float _timer = 0f;
    private float _timeStart = 0f;

    bool _isPlaying = false;

    public void InitTimer(float timer)
    {
        _timer = timer;
    }

    public void StartTimer(float timer)
    {
        if (_timer <= 0f)
            InitTimer(timer);

        StartTimer();
    }

    public void RestartTimer(float timer)
    {
        if (_timer <= 0f)
            InitTimer(timer);

        _isPlaying = false;
        StartTimer();
    }

    public void StartTimer()
    {
        if (_isPlaying || _timer == 0f) return;

        _timeStart = Time.time;
        _isPlaying = true;

        // Debug.Log("StartTimer");
    }

    public bool HaveCompletedTimer()
    {
        if (_isPlaying == false) return false;


        if (Time.time - _timeStart >= _timer)
        {
            _isPlaying = false;
            return true;
        }

        return false;
    }

    public bool HaveStartTimer()
    {
        return _isPlaying;
    }

    public void ClearTimer()
    {
        _timer = 0f;
        _isPlaying = false;
    }

    public void StopTimer()
    {
        _isPlaying = false;
    }

    public void ResetTimer()
    {
        _timeStart = Time.time;
        _isPlaying = true;
    }
    
    public float GetPercent()
    {
        return (Time.time - _timeStart) / _timer;
    }
}
