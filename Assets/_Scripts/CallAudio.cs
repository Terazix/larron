using UnityEngine;

public class CallAudio : MonoBehaviour
{
    [SerializeField] string _nameSound;
    [SerializeField] bool _playAtStart = false;

    public void PlaySound()
    {
        SoundSystem.Instance.PlaySound(_nameSound, transform.position, SoundSystem.Distance.Close);
    }
}
