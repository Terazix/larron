using System;
using UnityEngine;

public class DynamicCollider : MonoBehaviour
{
    [SerializeField] private Transform[] lengthAnchors = new Transform[2];
    [SerializeField] private float width = 0.2f;
    [SerializeField] private float height = 0.2f;
    [SerializeField] private BoxCollider dynamicCollider;

    public bool Activated { get; set; }

    public Transform[] LengthAnchors { get => lengthAnchors; set => lengthAnchors = value; }

    void Update()
    {
        Vector3 size = Vector3.Scale(lengthAnchors[0].position - lengthAnchors[1].position, new Vector3(1, 0, 1));
        Vector3 center = (lengthAnchors[0].position + lengthAnchors[1].position) / 2;

        dynamicCollider.size = new Vector3(width, height, size.magnitude);
        dynamicCollider.center = new Vector3(0, transform.InverseTransformPoint(transform.position).y + (dynamicCollider.size.y / 2) , transform.InverseTransformPoint(center).z);
    }
}
