using UnityEngine;

[CreateAssetMenu(fileName = "NewDialogue", menuName = "Dialogue/DialogueData")]
public class DialogueData : ScriptableObject
{
    [TextArea(3, 10)]
    [SerializeField] private string[] _lines;

    [SerializeField] private Vector2 _positionOffset;

    #region Getters & Setters
    public string[] Lines => _lines;
    public Vector2 PositionOffset => _positionOffset;
    #endregion
}