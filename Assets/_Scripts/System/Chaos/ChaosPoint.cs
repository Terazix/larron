using System.Collections;
using UnityEngine;

public class ChaosPoint : MonoBehaviour
{
    [SerializeField] float _distance = 10f;

    [SerializeField] Rigidbody _rb;
    [SerializeField] Collider _collider;

    [Header("Settings")]
    float _timeBeforeGoMin = 0.8f;
    float _timeBeforeGoMax = 1.2f;
    float _timeToClaim = 0.5f;

    Vector3 _targetPosition;
    Vector3 screenPos;

    private void Start()
    {
        RectTransform rectTransform = ChaosSystem.Instance.SliderPosition;

        screenPos = RectTransformUtility.WorldToScreenPoint(
            null,
            rectTransform.position
        );
        _rb.AddForce(new Vector3(Random.Range(-2f,2f), 150, Random.Range(-2f, 2f)));


        StartCoroutine(GoToAddChaosPoint());
    }

    IEnumerator GoToAddChaosPoint()
    {
        yield return new WaitForSeconds(Random.Range(_timeBeforeGoMin,_timeBeforeGoMax));

        _rb.useGravity = false;
        _rb.linearVelocity = Vector3.zero;
        _collider.isTrigger = true;

        Vector3 StartPosition = _rb.position;

        TimeSystem timeSystem = new TimeSystem();
        timeSystem.StartTimer(_timeToClaim);

        while (!timeSystem.HaveCompletedTimer()) {

            _targetPosition = Camera.main.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, _distance));

            _rb.position = Vector3.Lerp(StartPosition, _targetPosition, timeSystem.GetPercent());

            yield return new WaitForFixedUpdate();
        }
        ChaosSystem.Instance.TriggerAction(1);

        Destroy(gameObject);
    }
}
