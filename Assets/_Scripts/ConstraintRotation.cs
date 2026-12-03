using UnityEngine;

public class ConstraintRotation : MonoBehaviour
{
    [SerializeField] private Transform constraint;

    void Update()
    {
        transform.localRotation = constraint.rotation;
    }
}
