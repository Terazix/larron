using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.InputSystem;

public class DialogueSystem : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _dialogueText;
    [SerializeField] private RectTransform _dialogueZone;
    [SerializeField] private float _typingSpeed = 0.05f;

    private DialogueData _currentDialogueData;
    private int _currentLineIndex = 0;
    private Coroutine _typingCoroutine;
    private bool _isTyping = false;
    private Vector2 _initialAnchoredPosition;

    public static bool IsDialogueActive { get; private set; }

    #region Getters & Setters
    public TextMeshProUGUI DialogueText
    {
        get => _dialogueText;
        set => _dialogueText = value;
    }

    public RectTransform DialogueZone
    {
        get => _dialogueZone;
        set => _dialogueZone = value;
    }
    #endregion

    private void Start()
    {
        if (_dialogueZone != null)
        {
            _initialAnchoredPosition = _dialogueZone.anchoredPosition;
            _dialogueZone.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        HandleInput();
    }

    private void HandleInput()
    {
        if (Mouse.current == null || _dialogueZone == null || !IsDialogueActive) return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePosition = Mouse.current.position.ReadValue();

            if (RectTransformUtility.RectangleContainsScreenPoint(_dialogueZone, mousePosition))
            {
                NextLine();
            }
        }
    }

    public void StartDialogue(DialogueData data)
    {
        if (data == null || data.Lines.Length == 0) return;

        _currentDialogueData = data;
        _currentLineIndex = 0;
        IsDialogueActive = true;

        ApplyPositionOffset(data.PositionOffset);

        FreezeGame();
        _dialogueZone.gameObject.SetActive(true);
        _typingCoroutine = StartCoroutine(TypeLine());
    }

    private void ApplyPositionOffset(Vector2 offset)
    {
        if (_dialogueZone != null)
        {
            _dialogueZone.anchoredPosition = _initialAnchoredPosition + offset;
        }
    }

    public void NextLine()
    {
        if (_isTyping)
        {
            CompleteLine();
            return;
        }

        _currentLineIndex++;

        if (_currentLineIndex < _currentDialogueData.Lines.Length)
        {
            _typingCoroutine = StartCoroutine(TypeLine());
        }
        else
        {
            EndDialogue();
        }
    }

    private void CompleteLine()
    {
        if (_typingCoroutine != null) StopCoroutine(_typingCoroutine);
        _dialogueText.text = _currentDialogueData.Lines[_currentLineIndex];
        _isTyping = false;
    }

    private void EndDialogue()
    {
        IsDialogueActive = false;
        _dialogueText.text = string.Empty;
        _dialogueZone.gameObject.SetActive(false);
        UnfreezeGame();
    }

    private void FreezeGame() => Time.timeScale = 0f;
    private void UnfreezeGame() => Time.timeScale = 1f;

    private IEnumerator TypeLine()
    {
        _isTyping = true;
        _dialogueText.text = string.Empty;

        foreach (char letter in _currentDialogueData.Lines[_currentLineIndex].ToCharArray())
        {
            _dialogueText.text += letter;
            yield return new WaitForSecondsRealtime(_typingSpeed);
        }

        _isTyping = false;
    }
}