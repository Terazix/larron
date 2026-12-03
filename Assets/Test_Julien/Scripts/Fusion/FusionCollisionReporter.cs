using UnityEngine;

public class FusionCollisionReporter : MonoBehaviour
{
    private FusionIdentity _fusionIdentity;

    private void Awake()
    {
        _fusionIdentity = GetComponent<FusionIdentity>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        FusionIdentity otherIdentity = collision.collider.GetComponent<FusionIdentity>();

        if (otherIdentity == null)
        {
            otherIdentity = collision.collider.GetComponentInParent<FusionIdentity>();
        }

        if (otherIdentity == null)
        {
            return;
        }

        Vector3 spawnPosition = transform.position;

        if (collision.contactCount > 0)
        {
            spawnPosition = collision.GetContact(0).point;
        }

        if (FusionManager.Instance != null)
        {
            FusionManager.Instance.TryFuse(_fusionIdentity, otherIdentity, spawnPosition);
        }
    }
}