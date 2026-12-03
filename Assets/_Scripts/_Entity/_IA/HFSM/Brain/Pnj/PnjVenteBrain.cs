using UnityEngine;

public class PnjVenteBrain : PnjObjectBrain
{
    [Header("Pnj Vente")]
    [SerializeField] private CivilBrain _client; // TODO Diego Debug

    protected MoveSecurityVenteController _moveSecurityVenteController;
    private Look_SV_Controller _lookForgeronController;

    private bool _haveCompletedObserve = false;
    private bool _passToObserve = false;

    private Vector3 _idlePosition;

    public Vector3 IdlePosition => _idlePosition;
    public CivilBrain Client => _client;
    public MoveSecurityVenteController Move_SV_Controller => _moveSecurityVenteController;
    public Look_SV_Controller Look_SV_Controller => _lookForgeronController;


    public bool HaveOrder => _client != null;
    public bool HaveCompletedObserve => _haveCompletedObserve;
    public bool PassToObserve => _passToObserve;

    public virtual bool HaveElementSteal => false;

    protected override void Awake()
    {
        base.Awake();

        if (MoveController is MoveSecurityVenteController moveSV)
            _moveSecurityVenteController = moveSV;


        if (LookController is Look_SV_Controller forgeronLookController)
            _lookForgeronController = forgeronLookController;
    }

    public virtual void SetClient(CivilBrain client)
    {
        _client = client;
    }

    protected void SetIdlePosition(Vector3 idlePosition)
    {
        _idlePosition = idlePosition;
    }

    public void SetHaveCompletedObserve(bool value)
    {
        _haveCompletedObserve = value;
    }

    public void SetPassToObserve(bool value)
    {
        _passToObserve = value;
    }
}
