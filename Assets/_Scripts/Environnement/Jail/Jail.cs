using UnityEngine;

public class Jail : MonoBehaviour
{
    [SerializeField] Transform _spawnPotion;
    [SerializeField] GameObject _prefabPotion;

    private void Start()
    {
        SavingLocal.Instance.LocalSave.LarronData.SetAreaLarron("Jail");
        if (!SavingLocal.Instance.LocalSave.LarronData.HaveFinishTuto)
        {
            Instantiate(_prefabPotion, _spawnPotion);

            // TODO Cedric SetDialogue
        }
        SavingLocal.Instance.SaveLocalData();
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            SavingLocal.Instance.LocalSave.LarronData.SetAreaLarron("MarketJail");
            SceneManager.Instance.LoadByName("Map_4");
            SavingLocal.Instance.SaveLocalData();
        }
    }
}
