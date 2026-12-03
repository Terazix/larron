using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;
using UnityEngine.AI;


[SuppressMessage("ReSharper", "InconsistentNaming")]
public class CivilBrain : PnjSecurityBrain
{
    private static readonly HashSet<CivilBrain> _allCivils = new();

    [Header("Targets")]
    [SerializeField] private Transform _idlePoint;
    [SerializeField] private List<Transform> _talkZones = new();
    [SerializeField] private List<CivilBuyQueueZone> _buyZones = new();

    [Header("Wander")]
    [SerializeField] private float _wanderStopDistance = 1.2f;
    [SerializeField] private Vector2 _wanderDelayRange = new(0.8f, 2f);
    [SerializeField] private bool _enableRandomPause = true;
    [SerializeField] private float _pauseChancePerStop = 0.35f;
    [SerializeField] private Vector2 _pauseDurationRange = new(1.2f, 2.8f);
    [SerializeField] private float _pauseRotateSpeed = 90f;

    [Header("Detection Zones")]
    [SerializeField] private float _talkZoneRadius = 3f;
    [SerializeField] private float _civilDetectionRadius = 1.8f;

    [Header("Flags")]
    [SerializeField] private bool _wantToTalk;
    [SerializeField] private bool _wantToBuy;
    [SerializeField] private bool _hasTalked;
    [SerializeField] private bool _hasBought;

    [Header("Config")]
    [SerializeField] private float _arriveDistance = 1.5f;
    [SerializeField] private float _talkDuration = 2.5f;
    [SerializeField] private float _buyDuration = 2.0f;
    [SerializeField] private float _talkWaitTimeout = 4f;

    [Header("Civil Security")]
    [SerializeField] private Cage _cageVillage;
    [SerializeField] private Cage _cageMarket;

    [Header("Order")]
    [SerializeField] List<string> _objsOrder;
    [SerializeField] string ee;

    private float _actionEndTime;
    private float _talkWaitEndTime;
    private float _nextTalkTryTime;
    private float _nextWanderPickTime;
    private Vector3 _currentWanderTarget;
    private bool _hasWanderTarget;
    private bool _isInWanderPause = true;
    private float _wanderPauseEndTime;
    private float _wanderPauseDirection;
    private Transform _currentTalkZone;
   [SerializeField] private CivilBuyQueueZone _currentBuyQueue; // TODO Diego debug
    private bool _isWaitingForTalkPartner;

    public Transform IdlePoint => _idlePoint;
    public Transform TalkZoneDiego => _currentTalkZone;

    public bool WantToTalk { get => _wantToTalk; set => _wantToTalk = value; }
    public bool WantToBuy { get => _wantToBuy; set => _wantToBuy = value; }
    public bool HasTalked { get => _hasTalked; set => _hasTalked = value; }
    public bool HasBought { get => _hasBought; set => _hasBought = value; }


    public List<string> Order => _objsOrder;
    public bool ValidateOrder => _objsOrder.Count <= 0;
    public float TalkDuration => _talkDuration;
    public float BuyDuration => _buyDuration;
    public Vector3 LarronPosition => _larron.LarronTransform.position;
    public Cage CageVillage => _cageVillage;
    public Cage CageMarket => _cageMarket;

    protected override void Awake()
    {
        base.Awake();

        AddGlobalTransition<CivilTalkMode>(new WantTalk());
        AddGlobalTransition<CivilBuyMode>(new WantBuy());
        AddGlobalTransition<CivilIdleMode>(new ShouldIdle());



        //AddMode<CivilIdleMode>();
        //AddMode<CivilTalkMode>();
        AddMode<SecurityCivilMode>();

        ChangeMode(typeof(CivilIdleMode));
    }

    private void OnEnable()
    {
        _allCivils.Add(this);
    }

    private void OnDisable()
    {
        LeaveBuyQueue();
        _allCivils.Remove(this);
    }

    private void LateUpdate()
    {
        RefreshIntentions();
        ee = CurrentMode.CurrentState.GetType().Name;
    }

    private void AddGlobalTransition<T>(IAStateCondition condition, int priority = 0) where T : Mode
    {
        Transition transition = new(priority);
        Condition c = new();
        c.AddOperation(condition, OPERATION_HFSM.NULL);
        transition.AddCondition(c);

        AddModeTransition<T>(transition);
    }

    public void MoveTo(Transform target)
    {
        if (target == null || Agent == null) return;
        Agent.isStopped = false;
        Agent.SetDestination(target.position);
    }

    public void MoveTo(Vector3 targetPosition)
    {
        if (Agent == null) return;
        Agent.isStopped = false;

        AnimatorControler.ActiveParameters("IsWalking", true);
        ResetSpeed();
        Agent.SetDestination(targetPosition);
    }

    public void StopMoving()
    {
        if (Agent == null) return;
        Agent.isStopped = true;

        Agent.SetDestination(transform.position);
        Agent.ResetPath();
        AnimatorControler.ActiveParameters("IsWalking", false);
    }

    public void ResumeWanderNow()
    {
        _hasWanderTarget = false;
        _nextWanderPickTime = 0f;
        _isInWanderPause = true;
        _wanderPauseEndTime = 0f;
    }

    public bool ArrivedTo(Transform target, float customDistance = -1f)
    {
        if (target == null || Agent == null) return false;
        float d = customDistance > 0f ? customDistance : _arriveDistance;
        return Vector3.Distance(Agent.transform.position, target.position) <= d;
    }

    public bool ArrivedTo(Vector3 target, float customDistance = -1f)
    {
        if (Agent == null) return false;
        float d = customDistance > 0f ? customDistance : _arriveDistance;
        return Vector3.Distance(Agent.transform.position, target) <= d;
    }

    public void StartActionTimer(float duration)
    {
        _actionEndTime = Time.time + duration;
    }

    public bool IsActionDone()
    {
        return Time.time >= _actionEndTime;
    }

    public void CompleteTalk()
    {
        _hasTalked = true;
        _wantToTalk = false;
        _currentTalkZone = null;
        _isWaitingForTalkPartner = false;
        _nextTalkTryTime = Time.time + _talkWaitTimeout;
    }

    public void CompleteBuy()
    {
        _hasBought = true;
        _wantToBuy = false;
        _objsOrder.Clear();
        LeaveBuyQueue();
    }

    public bool HasTalkTarget()
    {
        return _currentTalkZone != null;
    }

    public bool IsAtTalkZone()
    {
        return _currentTalkZone != null && ArrivedTo(_currentTalkZone);
    }

    public bool CanStartTalkNow()
    {
        if (!IsAtTalkZone()) return false;
        return HasOtherCivilInCurrentTalkZone();
    }

    public bool IsWaitingForTalkPartnerTimedOut()
    {
        return _isWaitingForTalkPartner && Time.time >= _talkWaitEndTime;
    }

    public bool HasBuyQueueTarget()
    {
        return _currentBuyQueue != null;
    }

    public Vector3 GetCurrentBuyMoveTarget()
    {
        if (_currentBuyQueue == null)
            return transform.position;

        return _currentBuyQueue.GetTargetPositionFor(this);
    }

    public bool CanStartBuyAction()
    {
        if (_currentBuyQueue == null) return false;
        if (!_currentBuyQueue.IsInQueue(this)) return false;

        return _currentBuyQueue.IsFirst(this) && ArrivedTo(_currentBuyQueue.GetTargetPositionFor(this));
    }

    public void TickWander()
    {
        if (Agent == null) return;

        if (_isInWanderPause)
        {
            TickPauseLookAround();
            return;
        }

        if (_hasWanderTarget)
        {
            if (!HasReachedCurrentWanderTarget())
                return;

            _hasWanderTarget = false;

            if (TryStartRandomPause())
                return;
        }

        if (Time.time < _nextWanderPickTime)
            return;

        if (TryGetWanderTarget(out Vector3 nextTarget))
        {
            _currentWanderTarget = nextTarget;
            _hasWanderTarget = true;
            MoveTo(_currentWanderTarget);
        }

        float minDelay = Mathf.Min(_wanderDelayRange.x, _wanderDelayRange.y);
        float maxDelay = Mathf.Max(_wanderDelayRange.x, _wanderDelayRange.y);
        _nextWanderPickTime = Time.time + Random.Range(minDelay, maxDelay);
    }

    private bool TryStartRandomPause()
    {
        if (!_enableRandomPause)
            return false;

        if (Random.value > Mathf.Clamp01(_pauseChancePerStop))
            return false;

        float minDuration = Mathf.Min(_pauseDurationRange.x, _pauseDurationRange.y);
        float maxDuration = Mathf.Max(_pauseDurationRange.x, _pauseDurationRange.y);

        _isInWanderPause = true;
        _wanderPauseEndTime = Time.time + Random.Range(minDuration, maxDuration);
        _wanderPauseDirection = Random.value < 0.5f ? -1f : 1f;

        StopMoving();
        return true;
    }

    private void TickPauseLookAround()
    {
        if (Agent != null)
            Agent.isStopped = true;

        AnimatorControler.ActiveParameters("IsWalking", false);

        if (_pauseRotateSpeed > 0f)
            transform.Rotate(0f, _wanderPauseDirection * _pauseRotateSpeed * Time.deltaTime, 0f);

        if (Time.time < _wanderPauseEndTime)
            return;

        _isInWanderPause = false;
        _nextWanderPickTime = 0f;
    }

    private bool HasReachedCurrentWanderTarget()
    {
        if (!_hasWanderTarget || Agent == null) return true;
        if (Agent.pathPending) return false;

        return Vector3.Distance(Agent.transform.position, _currentWanderTarget) <= _wanderStopDistance;
    }

    private bool TryGetWanderTarget(out Vector3 target)
    {
        NavMeshTriangulation triangulation = NavMesh.CalculateTriangulation();
        if (triangulation.indices == null || triangulation.indices.Length < 3 || triangulation.vertices == null || triangulation.vertices.Length < 3)
        {
            target = transform.position;
            return false;
        }

        int triangleStart = Random.Range(0, triangulation.indices.Length / 3) * 3;
        Vector3 a = triangulation.vertices[triangulation.indices[triangleStart]];
        Vector3 b = triangulation.vertices[triangulation.indices[triangleStart + 1]];
        Vector3 c = triangulation.vertices[triangulation.indices[triangleStart + 2]];

        float r1 = Random.value;
        float r2 = Random.value;
        float sqrtR1 = Mathf.Sqrt(r1);

        Vector3 candidate = ((1f - sqrtR1) * a) + ((sqrtR1 * (1f - r2)) * b) + ((sqrtR1 * r2) * c);

        if (NavMesh.SamplePosition(candidate, out NavMeshHit _, 1f, Agent.areaMask))
        {
            target = candidate;
            return true;
        }

        target = transform.position;
        return false;
    }

    private void RefreshIntentions()
    {
        if (_hasTalked && Time.time >= _nextTalkTryTime && !IsInsideAnyTalkZone())
            _hasTalked = false;

        if (_hasBought)
            return;

        if (_currentBuyQueue == null)
            TryJoinNearbyBuyQueue();

        bool shouldBuy = !_hasBought && _currentBuyQueue != null;

        if (shouldBuy)
        {
            _wantToBuy = true;
            _wantToTalk = false;
            _isWaitingForTalkPartner = false;
            return;
        }

        Transform nearestTalkZone = null;
        bool hasZoneInRange = !_hasTalked && Time.time >= _nextTalkTryTime && TryGetNearestTalkZoneInRange(out nearestTalkZone);

        if (_wantToTalk && _currentTalkZone != null)
        {
            if (CanStartTalkNow())
            {
                _isWaitingForTalkPartner = false;
                return;
            }

            if (IsAtTalkZone())
            {
                if (!_isWaitingForTalkPartner)
                {
                    _isWaitingForTalkPartner = true;
                    _talkWaitEndTime = Time.time + _talkWaitTimeout;
                }
                else if (IsWaitingForTalkPartnerTimedOut())
                {
                    _wantToTalk = false;
                    _currentTalkZone = null;
                    _isWaitingForTalkPartner = false;
                    _nextTalkTryTime = Time.time + _talkWaitTimeout;
                }
            }

            return;
        }

        if (hasZoneInRange)
        {
            _currentTalkZone = nearestTalkZone;
            _wantToTalk = true;
            _isWaitingForTalkPartner = false;
        }
    }

    private bool HasOtherCivilInCurrentTalkZone()
    {
        if (_currentTalkZone == null) return false;

        float zoneSqr = _talkZoneRadius * _talkZoneRadius;

        foreach (CivilBrain otherCivil in _allCivils)
        {
            if (otherCivil == null || otherCivil == this) continue;
            if (!otherCivil.HasTalkTarget()) continue;
            if (otherCivil.TalkZoneDiego != _currentTalkZone) continue;

            float dToZone = (otherCivil.transform.position - _currentTalkZone.position).sqrMagnitude;
            if (dToZone <= zoneSqr)
                return true;
        }

        return false;
    }

    private bool IsInsideAnyTalkZone()
    {
        float zoneSqr = _talkZoneRadius * _talkZoneRadius;

        for (int i = 0; i < _talkZones.Count; i++)
        {
            Transform zone = _talkZones[i];
            if (zone == null) continue;

            float d = (zone.position - transform.position).sqrMagnitude;
            if (d <= zoneSqr)
                return true;
        }

        return false;
    }


    public void AddObj(string obj)
    {
        _objsOrder.Add(obj);
    }

    public void RecupObj(Info_Object obj)
    {
        foreach (var item in _objsOrder)
        {
            if (item.Equals(obj.GetObjectName()))
            {
                _objsOrder.Remove(item);
                return;
            }
        }
    }

    public string GetOrderElement()
    {
        return _objsOrder[0];
    }

    private bool TryGetNearestTalkZoneInRange(out Transform nearest)
    {
        nearest = null;
        float bestSqr = float.MaxValue;
        float zoneSqr = _talkZoneRadius * _talkZoneRadius;

        for (int i = 0; i < _talkZones.Count; i++)
        {
            Transform zone = _talkZones[i];
            if (zone == null) continue;

            float d = (zone.position - transform.position).sqrMagnitude;
            if (d <= zoneSqr && d < bestSqr)
            {
                bestSqr = d;
                nearest = zone;
            }
        }

        return nearest != null;
    }

    private void TryJoinNearbyBuyQueue()
    {
        CivilBuyQueueZone nearestQueue = null;
        float bestSqr = float.MaxValue;

        for (int i = 0; i < _buyZones.Count; i++)
        {
            CivilBuyQueueZone zone = _buyZones[i];
            if (zone == null) continue;
            if (!zone.IsInJoinRange(transform.position)) continue;
            if (!zone.CanJoin(this)) continue;

            float d = (zone.transform.position - transform.position).sqrMagnitude;
            if (d < bestSqr)
            {
                bestSqr = d;
                nearestQueue = zone;
            }
        }

        if (nearestQueue != null && nearestQueue.TryJoin(this))
            _currentBuyQueue = nearestQueue;
    }

    private void LeaveBuyQueue()
    {
        if (_currentBuyQueue == null) return;
        _currentBuyQueue.Leave(this);
        _currentBuyQueue = null;
    }
}
