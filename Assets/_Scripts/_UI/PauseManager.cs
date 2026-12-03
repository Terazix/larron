using UnityEngine;
using UnityEngine.InputSystem;

public class PauseManager : MonoBehaviour
{
    [SerializeField] private InputAction _pauseAction;
    [SerializeField] private bool _isPaused;
    [SerializeField] private GameObject _pauseMenu;

    #region Getters & Setters
    public InputAction PauseAction
    {
        get => _pauseAction;
        set => _pauseAction = value;
    }

    public bool IsPaused
    {
        get => _isPaused;
        set => _isPaused = value;
    }

    public GameObject PauseMenu
    {
        get => _pauseMenu;
        set => _pauseMenu = value;
    }
    #endregion

    private void Awake()
    {
        _pauseAction?.Enable();

        if (_pauseMenu != null)
        {
            _pauseMenu.SetActive(false);
        }
    }

    private void Update()
    {
        if (_pauseAction != null && _pauseAction.triggered)
        {
            if (!DialogueSystem.IsDialogueActive)
            {
                TogglePause();
            }
        }
    }

    private void TogglePause()
    {
        _isPaused = !_isPaused;

        Time.timeScale = _isPaused ? 0f : 1f;

        if (_pauseMenu != null)
        {
            _pauseMenu.SetActive(_isPaused);
        }

        Cursor.lockState = _isPaused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = _isPaused;
    }

    private void OnDestroy()
    {
        _pauseAction?.Disable();
    }
}