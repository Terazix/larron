
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;

public class LarronChest_Spawn : MonoBehaviour
{
    [SerializeField] List<GameObject> _larronChests;

    private void Start()
    {
        //GameObject tmp = Instantiate(_larronChests[0]);
        int larronChest = SavingLocal.Instance.LocalSave.LarronData.HoldingChest;


        if(larronChest < 0)
            return;


        for (int i = 0; i < _larronChests.Count; i++)
        {
            LarronChest chest = _larronChests[i].GetComponent<LarronChest>();
            Debug.Log($"larronChest : {chest.IndexChest} == {larronChest}");

            if (chest.IndexChest == larronChest)
            {
                GameObject tmp = Instantiate(_larronChests[i],transform);
                SavingLocal.Instance.LocalSave.LarronData.SetHoldingChest(-1);
            }
        }
    }
}
