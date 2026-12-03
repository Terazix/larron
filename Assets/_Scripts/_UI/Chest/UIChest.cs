using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIChest : MonoBehaviour
{
    [SerializeField] GameObject _emeraude;
    [SerializeField] GameObject _forsure;
    [SerializeField] GameObject _theoffice;
    [SerializeField] GameObject _kebab;

    [SerializeField] Image _percentBar;
    [SerializeField] TextMeshProUGUI _percentValue;

    int count = 0;

    private void Awake()
    {
        _emeraude.SetActive(false);
        _forsure.SetActive(false);
        _theoffice.SetActive(false);
        _kebab.SetActive(false);
    }

    private void Start()
    {
        if (CheckChest(Enum_LarronChest.Tacos))
            AddChest(Enum_LarronChest.Tacos);
        if (CheckChest(Enum_LarronChest.Lunettes))
            AddChest(Enum_LarronChest.Lunettes);
        if (CheckChest(Enum_LarronChest.Emeraude))
            AddChest(Enum_LarronChest.Emeraude);
        if (CheckChest(Enum_LarronChest.Tasse))
            AddChest(Enum_LarronChest.Tasse);

        _percentBar.fillAmount = count / 4f;
        _percentValue.text = $"{(int)((count / 4f) * 100)} %";
    }

    private bool CheckChest(Enum_LarronChest enumChest)
    {
        if (SavingLocal.Instance.LocalSave.ChestData.LarronChest[(int)enumChest])
        {
            return true;
        }
        return false;
    }

    public void AddChest(Enum_LarronChest enumChest)
    {
        GameObject go = GetGameObject(enumChest);

        count++;
        go.SetActive(true);

        _percentBar.fillAmount = count / 4f;
        _percentValue.text = $"{(int)((count / 4f) * 100)} %";
    }

    private GameObject GetGameObject(Enum_LarronChest enumChest)
    {
        switch (enumChest)
        {
            case Enum_LarronChest.Tacos:
                return _kebab;
            case Enum_LarronChest.Lunettes:
                return _forsure;
            case Enum_LarronChest.Emeraude:
                return _emeraude;
            case Enum_LarronChest.Tasse:
                return _theoffice;
            default: return null;
        }
    }
}
