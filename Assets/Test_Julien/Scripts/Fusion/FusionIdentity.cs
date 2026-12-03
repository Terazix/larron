using UnityEngine;

[RequireComponent(typeof(FusionCollisionReporter))]
public class FusionIdentity : MonoBehaviour
{
    [SerializeField] private FusionObjectId _objectId = FusionObjectId.None;
    [SerializeField] private FusionCapability _capabilities = FusionCapability.None;
    [SerializeField] private bool _canFuse = true;
    [SerializeField] private bool _canBeConsumed = true;

    public FusionObjectId ObjectId => _objectId;
    public FusionCapability Capabilities => _capabilities;
    public bool CanFuse => _canFuse;
    public bool CanBeConsumed => _canBeConsumed;

    public bool MatchesObjectId(FusionObjectId objectId)
    {
        return _objectId == objectId;
    }

    public bool HasCapability(FusionCapability capability)
    {
        return capability != FusionCapability.None &&
               (_capabilities & capability) == capability;
    }
}