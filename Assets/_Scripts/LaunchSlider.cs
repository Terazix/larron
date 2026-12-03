using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LaunchSlider : MonoBehaviour
{
    [SerializeField] GameObject parent;
    [SerializeField] Image slider;
    [SerializeField] Slider value;
    [SerializeField] float timeBeforeDeactivate = 1f;

    public Action FailedLaunch { get; set; }

    private float _time;
    private bool _launching;

    void Update()
    {
        if (!_launching)
            return;
            
        _time += Time.deltaTime;
        if (_time <= value.maxValue)
            value.value = _time;
        else
        {
            StopLaunch();
            FailedLaunch.Invoke();
        }
    }

    public void StartLaunch()
    {
        value.value = 0;
        _time = 0;
        parent.SetActive(true);
        _launching = true;
    }

    public float StopLaunch()
    {
        if (parent.activeSelf)
            StartCoroutine(DisableBar());
        _launching = false;
        float total = _time / value.maxValue;
        _time = 0;
        return total;
    }

    IEnumerator DisableBar()
    {
        yield return new WaitForSeconds(timeBeforeDeactivate);
        if (!_launching)
            parent.SetActive(false);
        yield return 0;
    }
}
