using UnityEngine;

public class Shifu_Painting : MonoBehaviour
{
    [SerializeField] SerializeDictionary<Enum_LarronChest,Painting> _paintings;

    int _nbCollectedChest = 0;

    private void Start()
    {
        for (int i= 0; i < (int)Enum_LarronChest.COUNT; i++)
        {
            if (!SavingLocal.Instance.LocalSave.ChestData.LarronChest[i]){
                continue;
            }
            UnlockPainting((Enum_LarronChest)i);
        }
    }

    public void UnlockPainting(Enum_LarronChest chest)
    {
        if(_paintings[chest] == null)
        {
            Debug.LogWarning("There is no Dissolve for the chest : " + chest);
            return;
        }
        _paintings[chest].Dissolve.UnDissolveObject();
        _nbCollectedChest++;
        if (_nbCollectedChest >= 4) AllSuccess.Instance?.AddCounter(EnumSuccess.PEINTRE_DANS_L_AME);
    }


}
