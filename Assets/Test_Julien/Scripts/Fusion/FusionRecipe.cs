using UnityEngine;

[System.Serializable]
public class FusionRecipeRequirement
{
    [SerializeField] private FusionMatchType _matchType = FusionMatchType.ObjectId;
    [SerializeField] private FusionObjectId _objectId = FusionObjectId.None;
    [SerializeField] private FusionCapability _capability = FusionCapability.None;

    public FusionMatchType MatchType => _matchType;
    public FusionObjectId ObjectId => _objectId;
    public FusionCapability Capability => _capability;

    public bool Matches(FusionIdentity identity)
    {
        if (_matchType == FusionMatchType.ObjectId)
        {
            return identity.ObjectId == _objectId;
        }

        return (identity.Capabilities & _capability) == _capability;
    }
}

[System.Serializable]
public class FusionRecipe
{
    [SerializeField] private FusionRecipeRequirement _firstRequirement = new FusionRecipeRequirement();
    [SerializeField] private FusionRecipeRequirement _secondRequirement = new FusionRecipeRequirement();
    [SerializeField] private GameObject _resultPrefab;
    [SerializeField] private GameObject _particuleFusion;
    [SerializeField] private AudioClip _soundFusion;

    public FusionRecipeRequirement FirstRequirement => _firstRequirement;
    public FusionRecipeRequirement SecondRequirement => _secondRequirement;
    public GameObject ResultPrefab => _resultPrefab;
    public GameObject ParticuleFusion => _particuleFusion;
    public AudioClip SoundFusion => _soundFusion;

    public bool Matches(FusionIdentity firstIdentity, FusionIdentity secondIdentity)
    {
        bool directMatch =
            _firstRequirement.Matches(firstIdentity) &&
            _secondRequirement.Matches(secondIdentity);

        bool reverseMatch =
            _firstRequirement.Matches(secondIdentity) &&
            _secondRequirement.Matches(firstIdentity);

        return directMatch || reverseMatch;
    }
}