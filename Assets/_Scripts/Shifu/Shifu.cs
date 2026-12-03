using UnityEngine;


public class Shifu : MonoBehaviour
{
    [SerializeField] Shifu_Collect_LarronChest _collectLarronChest;
    [SerializeField] Shifu_Painting _painting;

    [SerializeField] UIChest _uiChest;
    private void Awake()
    {
        _collectLarronChest.Init(this);
    }

    public void UnlockPainting(Enum_LarronChest index)
    {
        _painting.UnlockPainting(index);
    }

    public void LaunchDialogue(Enum_LarronChest index)
    {
        Debug.Log("LaunchDialogue");
        // Launch the associate Dialogue
    }

    public void GainSkin(Enum_LarronChest index)
    {
        Debug.Log("GainSkin");

        _uiChest.AddChest(index);

        // 4. SaveData
        SavingLocal.Instance.LocalSave.ChestData.SetLarronChest((int)index, true);
        SavingLocal.Instance.SaveLocalData();
    }
}
