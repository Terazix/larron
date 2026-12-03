using UnityEngine;

public class TrashCan : MonoBehaviour
{
    [SerializeField] private GameObject[] _objectsToSpawn;
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private float _spawnChance = 0.1f;

    public void Hit()
    {
        float roll = Random.Range(0f, 1f);
        if (roll <= _spawnChance)
        {
            SpawnObject();
            _spawnChance = 0.1f;
        }
        else
        {
            _spawnChance += 0.1f;
        }
    }

    private void SpawnObject()
    {
        if (_objectsToSpawn.Length == 0)
            return;

        int randomIndex = Random.Range(0, _objectsToSpawn.Length);
        GameObject prefab = _objectsToSpawn[randomIndex];

        GameObject obj = Instantiate(prefab, _spawnPoint.position, Quaternion.identity);

        Rigidbody rb = obj.GetComponent<Rigidbody>();
        if (rb != null)
        {
            Vector3 randomForce = new Vector3(
                Random.Range(-2f, 2f),
                Random.Range(4f, 6f),
                Random.Range(-2f, 2f)
            );

            rb.AddForce(randomForce, ForceMode.Impulse);
            rb.AddTorque(Random.insideUnitSphere * 5f, ForceMode.Impulse);
        }
    }

    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Hit();
        }
    }
}