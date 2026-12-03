using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class AddButtonAction : MonoBehaviour
{
    [SerializeField] Button _button;
    [SerializeField] UnityEvent _onClick;

    private void Start()
    {
        _button.onClick.AddListener(() => _onClick?.Invoke());
    }


    public void AddChangeScene()
    {
        SceneManager.Instance.LoadGame();
    }


    public void AddChangeSceneName(string nameScene)
    {
        SceneManager.Instance.LoadByName(nameScene);
    }
}
