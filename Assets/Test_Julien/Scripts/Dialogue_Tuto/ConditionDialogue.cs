using UnityEngine;

public abstract class ConditionDialogue : MonoBehaviour
{
    public abstract bool IsValid(GameObject player);
}