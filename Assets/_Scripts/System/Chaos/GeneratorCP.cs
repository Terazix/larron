using UnityEngine;

public class GeneratorCP : MonoBehaviour
{
    [SerializeField] GameObject _chaosPoint;

    bool s = true;
    private void FixedUpdate()
    {
        if (s)
        {
            Instantiate(_chaosPoint, transform.position, transform.rotation);
            s = false;
        }
    }
}
