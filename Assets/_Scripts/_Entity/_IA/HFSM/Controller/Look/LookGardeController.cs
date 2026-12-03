using UnityEngine;

public class LookGardeController : LookController
{    private GardeBrain Brain => _brain as GardeBrain;

    protected override void OnTriggerEnter(Collider other)
    {
        if (Brain == null) return;
        if (!other.CompareTag("Larron")) return;

        PlayerInteractions playerInteractions = other.GetComponent<PlayerInteractions>();

        Brain.SetLarron(playerInteractions);

        Brain.DetectLarron(playerInteractions?.transform);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Larron"))
        {
            _timer.RestartTimer(5f);
        }
    }
}
