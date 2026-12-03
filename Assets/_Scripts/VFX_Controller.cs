using UnityEngine;
using UnityEngine.VFX;

public class VFX_Controller : MonoBehaviour
{
    [SerializeField] VisualEffect _visualEffect;

    public void PlayVFX()
    {
        _visualEffect.Play();
    }

    public void StopVFX()
    {
        _visualEffect.Stop();
    }
}
