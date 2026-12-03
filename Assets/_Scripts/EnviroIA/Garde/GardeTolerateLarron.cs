
using System;
using UnityEngine;
using UnityEngine.UI;

public class GardeTolerateLarron : MonoBehaviour
{
    [SerializeField] private GardeWaitBrain _garde;
    [SerializeField] private AnimatorControler _animatorControler;

    [Header("Timer")]
    [SerializeField] private Image _background;
    [SerializeField, Range(2, 5)] private float _timeWait;


    private TimeSystem _waitTime = new();

    private TimeSystem _looseTimer = new();

    private void Awake()
    {
        _background.fillAmount = 0;
    }

    private void FixedUpdate()
    {
        if (_looseTimer.HaveStartTimer() == false) return;


        CompletedTimer();
    }

    private void Update()
    {
        if (_waitTime.HaveStartTimer() == false) return;

        if (_waitTime.HaveCompletedTimer())
        {
            _background.fillAmount = 1;
            _animatorControler.ActiveParameters("Atention", 2);
            _garde.SetCanChase(true);
        }
        else
        {
            _background.fillAmount = Mathf.Lerp(0, 1, _waitTime.GetPercent());
        }
    }

    public void Clear()
    {
        _animatorControler.ActiveParameters("Atention", 0);
        _animatorControler.gameObject.SetActive(false);

        _waitTime.ClearTimer();
        _background.fillAmount = 0;
    }

    void CompletedTimer()
    {
        if (_looseTimer.HaveCompletedTimer())
        {
            _looseTimer.ClearTimer();

            _garde.SetLarron(null);

            _garde.SetLoosLarron(true);

            Clear();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_garde.CurrentMode is SecurityMode) return;

        if (other.tag.Equals("Larron"))
        {
            Debug.Log("ShowLarron");

            _looseTimer.ClearTimer();

            _garde.SetLarron(other.transform);

            _animatorControler.gameObject.SetActive(true);

            _animatorControler.ClearEvent();

            _animatorControler.AddEvent(() =>
            {
                _waitTime.RestartTimer(_timeWait);
            });

            _animatorControler.ActiveParameters("Atention", 1);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag.Equals("Larron"))
        {
            Clear();

            _looseTimer.RestartTimer(10f);
        }
    }
}
