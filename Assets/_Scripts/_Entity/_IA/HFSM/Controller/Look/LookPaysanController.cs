using UnityEngine;

public class LookPaysanController : LookController
{
    protected override void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Larron"))
        {
            if (_brain is PaysanBrain paysan && _brain.CurrentMode.GetType() == typeof(PaysanSecurityModeHFSM) && other.TryGetComponent(out PlayerInteractions _larron))
            {
                paysan.SetLarron(_larron);
                paysan.SetIsLarronDetected(true);
                paysan.SetLarronTransform(other.transform);
                Debug.Log("Paysan: Larron detected in vision cone");
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Larron") )
        {
            _timer.RestartTimer(5f);
        }
    }
}
