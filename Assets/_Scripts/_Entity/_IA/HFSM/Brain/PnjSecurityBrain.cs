using UnityEngine;

public class PnjSecurityBrain : PnjInteractBrain
{
    [Header("Security")]
    [SerializeField] private LookController _lookController;
    [SerializeField] private Cage _cage;
    [SerializeField] private Transform _catchLock;
    [SerializeField] protected PlayerInteractions _larron;
    public PlayerInteractions Larron => _larron;

    private bool _looseLArron = false;

    public LookController LookController => _lookController;
    public Cage Cage => _cage;
    public Transform CatchLock => _catchLock;

    public bool HaveLooseLarron => _looseLArron;

    public bool HaveLarron => _larron != null;

    public void SetCage(Cage cage)
    {
        _cage = cage;
    }

    public void SetLoosLarron(bool value)
    {
        _looseLArron = value;
    }

    public void SetLarron(PlayerInteractions l)
    {
        _larron = l;
    }

    public void CatchLarron()
    {
        if (Larron != null)
            Larron.SetLarronCatch(true);

        Larron.LarronTransform.GetComponent<Grabable>().Interact(CatchLock);
    }

    public void LarronNotCatch()
    {
        if(Larron != null)
            Larron.SetLarronCatch(false);

        LarronStopIntaract();
    }

    public void LarronStopIntaract()
    {
        if (Larron.LarronTransform == null) return;

        Larron.LarronTransform.GetComponent<Grabable>().StopInteract();
    }
}

