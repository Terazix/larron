using UnityEngine;

public class EndDemo : MonoBehaviour
{
    [SerializeField] Animator _animator;
    [SerializeField] GameObject _player;



    private void OnTriggerEnter(Collider other)
    {
        _animator.gameObject.SetActive(true);
        _player.SetActive(false);
        return;
    }
}
