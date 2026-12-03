using UnityEngine;
using UnityEngine.VFX;

public class Bush : MonoBehaviour
{
    [SerializeField] VisualEffect _effect;

    private void OnTriggerEnter(Collider other)
    {
        _effect.Play();
    }
}
