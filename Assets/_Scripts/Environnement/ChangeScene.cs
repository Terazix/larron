using UnityEngine;


public class ChangeScene : MonoBehaviour
{
    [SerializeField] string _sceneName;

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag != "Player")
            return;

        SceneManager.Instance.LoadByName(_sceneName);
        SavingLocal.Instance.SaveLocalData();
    }
}
