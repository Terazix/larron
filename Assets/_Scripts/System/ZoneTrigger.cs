using UnityEngine;

public class ZoneTrigger : MonoBehaviour
{
    [SerializeField] private string _zoneName;
    [SerializeField] private GameObject _obj;

    private void Awake()
    {
        if (SavingLocal.Instance.LocalSave.LarronData.CanClimb && _obj != null)
            Destroy(_obj);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (SavingLocal.Instance.LocalSave.LarronData.AreaLarron.Contains("Cage")) return;

            if(_zoneName.Equals("Market") && _obj != null)
                Destroy(_obj);

            SavingLocal.Instance.LocalSave.LarronData.SetAreaLarron(_zoneName);
            SavingLocal.Instance.SaveLocalData();

            Debug.Log("Zone saved: " + _zoneName);
        }
    }
}