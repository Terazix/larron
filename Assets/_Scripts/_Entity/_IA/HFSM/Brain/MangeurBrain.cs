using System.Collections.Generic;
using UnityEngine;

public class MangeurBrain : IABrain
{
    [SerializeField] private AnimatorControler _animatorControler;
    [SerializeField] private Taverne _taverne;
    [SerializeField] private Transform _eatPosition;
    [SerializeField] private float _eatDuration = 5f;

    [Header ("Food")]
    [SerializeField] private List<GameObject> _eatList = new();
    [SerializeField] private GameObject _currentEat; // TODO Diego Debug

    private bool _foodEmpty = false;
    private bool _hasBeenServed = false;
    private bool _isPerformingAction = false;
    private bool _isActionCompleted = false;
    private bool _hasArrived = false;

    // ============================
    // GETTERS
    // ============================

    public AnimatorControler GetAnimatorControler() { return _animatorControler; }
    public Taverne GetTaverne() { return _taverne; }
    public Vector3 GetEatPosition() { return _eatPosition != null ? _eatPosition.position : transform.position; }
    public float GetEatDuration() { return _eatDuration; }
    public bool GetFoodEmpty() { return _foodEmpty; }
    public bool GetHasBeenServed() { return _hasBeenServed; }
    public bool GetIsPerformingAction() { return _isPerformingAction; }
    public bool GetIsActionCompleted() { return _isActionCompleted; }
    public bool GetHasArrived() { return _hasArrived; }

    // ============================
    // SETTERS
    // ============================

    public void SetFoodEmpty(bool value) { _foodEmpty = value; }
    public void SetHasBeenServed(bool value) { _hasBeenServed = value; }
    public void SetIsPerformingAction(bool value) { _isPerformingAction = value; }
    public void SetIsActionCompleted(bool value) { _isActionCompleted = value; }
    public void SetHasArrived(bool value) { _hasArrived = value; }

    // ============================
    // INITIALIZATION
    // ============================

    protected override void Awake()
    {
        AddMode<MangeurWorkModeHFSM>();
        ChangeMode(typeof(MangeurWorkModeHFSM));
    }


    public void ActiveEat()
    {
        int idx = Random.Range(0, _eatList.Count);

        _currentEat = _eatList[idx];

        _currentEat.SetActive(true);
    }

    public void DeactiveFood()
    {
        if (_currentEat == null) return;

        _currentEat.SetActive(false);

        _currentEat = null;
    }
}
