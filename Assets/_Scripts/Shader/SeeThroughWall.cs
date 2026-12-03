using System.Collections;
using Unity.VisualScripting;
using UnityEngine;


public enum ScalingPhase
{
    None,
    Up,
    Down,
}
public class SeeThroughWall : MonoBehaviour
{
    [Header("Setup Value")]
    [SerializeField] float _scaleShaderPlane = 1;
    [SerializeField] float _scaleDuration = 2.0f;
    [SerializeField] LayerMask _layerMask;
    [SerializeField] GameObject _childPlane;

    [SerializeField] ScalingPhase _scalingPhase;

    bool _isOpen = false;

    [SerializeField] float _timeBetweenRotate = 1f;
    bool _canRandomRotate = true;

    Camera _mainCamera;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _mainCamera = Camera.main;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        RaycastHit hit;

        if(_mainCamera == null)
            _mainCamera = Camera.main;  

        float distance = Vector3.Distance(transform.position, _mainCamera.transform.position) + 1;

        if (Physics.Linecast(_mainCamera.transform.position, transform.position, out hit, _layerMask))
        {
            if (transform.localScale.x != _scaleShaderPlane)
            {
                if (_scalingPhase != ScalingPhase.Up)
                {
                    StopAllCoroutines();

                    _scalingPhase = ScalingPhase.Up;
                    StartCoroutine(ScaleSphere(_scaleShaderPlane));
                }
            }
        }
        else
        {
            // Debug.Log("hit.transform.gameObject.name");
            if (transform.localScale.x != 0)
            {
                if (_scalingPhase != ScalingPhase.Down) {
                    StopAllCoroutines();

                    _scalingPhase = ScalingPhase.Down;
                    StartCoroutine(ScaleSphere(0));
                }
            }
        }


        if (_isOpen && _canRandomRotate)
        {
            transform.LookAt(_mainCamera.transform);

            _childPlane.transform.Rotate(new Vector3(0, Random.Range(-180, 180),0 ));
            _canRandomRotate = false;
            StartCoroutine(LoadTimeRandomRotate());
        }
    }

    IEnumerator ScaleSphere(float targetScale)
    {
        _isOpen = targetScale == 0 ? false : true;
        _canRandomRotate = true;

        TimeSystem ts = new TimeSystem();
        ts.StartTimer(_scaleDuration);

        Vector3 target = new Vector3(targetScale, targetScale, targetScale);
        Vector3 startScale = transform.localScale;
        while (!ts.HaveCompletedTimer())
        {
            Vector3 newScale = Vector3.Slerp(startScale, target, ts.GetPercent());
            transform.localScale = newScale;
            yield return null;
        }
        transform.localScale = target;
        yield return null;

    }

    IEnumerator LoadTimeRandomRotate()
    {
        yield return new WaitForSeconds(_timeBetweenRotate);
        _canRandomRotate = true;
    }

    //private void OnDrawGizmos()
    //{
    //    Gizmos.color = Color.green;
    //    Gizmos.DrawLine(_mainCamera.transform.position, transform.position);
    //}
}
