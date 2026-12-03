using System.Collections.Generic;
using UnityEngine;

public class FusionManager : MonoBehaviour
{
    public static FusionManager Instance { get; private set; }

    [SerializeField] private FusionRecipeDatabase _recipeDatabase;
    [SerializeField] private float _lockDuration = 0.2f;
    [SerializeField] private float _particleDestroyDelay = 2f;

    private Dictionary<string, float> _lockedPairs = new Dictionary<string, float>();

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        RemoveExpiredLocks();
    }

    public void TryFuse(FusionIdentity firstIdentity, FusionIdentity secondIdentity, Vector3 spawnPosition)
    {
        if (!firstIdentity.CanFuse || !secondIdentity.CanFuse)
        {
            return;
        }

        string lockKey = GetLockKey(firstIdentity, secondIdentity);

        if (IsLocked(lockKey))
        {
            return;
        }

        if (!_recipeDatabase.TryGetRecipe(firstIdentity, secondIdentity, out FusionRecipe recipe))
        {
            return;
        }

        Lock(lockKey);
        ExecuteFusion(recipe, firstIdentity, secondIdentity, spawnPosition);
        ChaosSystem.Instance?.CreateChaosPoint(ChaosAction.Fusion, spawnPosition);
    }

    private void ExecuteFusion(FusionRecipe recipe, FusionIdentity firstIdentity, FusionIdentity secondIdentity, Vector3 spawnPosition)
    {
        Instantiate(recipe.ResultPrefab, spawnPosition, Quaternion.identity);

        PlayFusionParticle(recipe, spawnPosition);
        PlayFusionSound(recipe, spawnPosition);

        if (firstIdentity.CanBeConsumed)
        {
            Destroy(firstIdentity.gameObject);
        }

        if (secondIdentity.CanBeConsumed)
        {
            Destroy(secondIdentity.gameObject);
        }
    }

    private void PlayFusionParticle(FusionRecipe recipe, Vector3 spawnPosition)
    {
        if (recipe.ParticuleFusion == null)
        {
            return;
        }

        GameObject particleObject = Instantiate(recipe.ParticuleFusion, spawnPosition, Quaternion.identity);
        Destroy(particleObject, _particleDestroyDelay);
    }

    private void PlayFusionSound(FusionRecipe recipe, Vector3 spawnPosition)
    {
        if (recipe.SoundFusion == null)
        {
            return;
        }

        AudioSource.PlayClipAtPoint(recipe.SoundFusion, spawnPosition);
    }

    private string GetLockKey(FusionIdentity firstIdentity, FusionIdentity secondIdentity)
    {
        int firstId = firstIdentity.GetInstanceID();
        int secondId = secondIdentity.GetInstanceID();

        if (firstId < secondId)
        {
            return firstId + "_" + secondId;
        }

        return secondId + "_" + firstId;
    }

    private bool IsLocked(string lockKey)
    {
        if (!_lockedPairs.ContainsKey(lockKey))
        {
            return false;
        }

        return Time.time < _lockedPairs[lockKey];
    }

    private void Lock(string lockKey)
    {
        _lockedPairs[lockKey] = Time.time + _lockDuration;
    }

    private void RemoveExpiredLocks()
    {
        List<string> keysToRemove = new List<string>();

        foreach (KeyValuePair<string, float> pair in _lockedPairs)
        {
            if (Time.time >= pair.Value)
            {
                keysToRemove.Add(pair.Key);
            }
        }

        foreach (string key in keysToRemove)
        {
            _lockedPairs.Remove(key);
        }
    }

    public bool CanFuse(FusionIdentity firstIdentity, FusionIdentity secondIdentity)
    {
        if (firstIdentity == null || secondIdentity == null)
        {
            return false;
        }

        if (!firstIdentity.CanFuse || !secondIdentity.CanFuse)
        {
            return false;
        }

        if (_recipeDatabase == null)
        {
            return false;
        }

        return _recipeDatabase.TryGetRecipe(firstIdentity, secondIdentity, out _);
    }
}