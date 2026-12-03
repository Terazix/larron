using UnityEngine;

public class WaterRespawn : MonoBehaviour
{
    [SerializeField] private Transform _waterRespawn;


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.tag.Equals("Player") == false) return;

        collision.transform.position = _waterRespawn.position;
    }
}
