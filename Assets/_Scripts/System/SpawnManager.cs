using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private Transform _player;

    [SerializeField] private Transform _villageSpawn;
    [SerializeField] private Transform _marketSpawn;
    [SerializeField] private Transform _marketJailSpawn;
    [SerializeField] private Transform _cageVillageSpawn;
    [SerializeField] private Transform _cageMarketSpawn;

    private void Start()
    {
        LoadPlayerPosition();
    }

    public void LoadPlayerPosition()
    {
        string area = SavingLocal.Instance.LocalSave.LarronData.AreaLarron;

        switch (area)
        {
            case "Village":
                _player.position = _villageSpawn.position;
                break;
            case "Market":
                _player.position = _marketSpawn.position;
                break;
            case "MarketJail":
                _player.position = _marketJailSpawn.position;
                break;
            case "CageVillage":
                _player.position = _cageVillageSpawn.position;
                break;
            case "CageMarket":
                _player.position = _cageMarketSpawn.position;
                break;

            default:
                _player.position = _villageSpawn.position;
                break;
        }
    }
}