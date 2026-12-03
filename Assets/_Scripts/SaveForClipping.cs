using UnityEngine;

public class SaveForClipping : MonoBehaviour
{

    [SerializeField] SpawnManager spawnManager;


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player")){
            spawnManager.LoadPlayerPosition();
        }
    }
}
