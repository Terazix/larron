using System.Collections;
using UnityEngine;

public abstract class EffectDialogue : MonoBehaviour
{
    public abstract IEnumerator OnBeforeDialogue(GameObject player);

     public abstract IEnumerator OnAfterDialogue(GameObject player);
}