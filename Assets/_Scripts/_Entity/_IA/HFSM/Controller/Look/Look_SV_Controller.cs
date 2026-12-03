using Unity.VisualScripting;
using UnityEngine;

public class Look_SV_Controller : LookController
{
    private PnjVenteBrain _pnj;
    [SerializeField] private PlayerInteractions _larron = null; // TODO Diego Debug
    [SerializeField] private Info_Obj_Stall _objSteal; // TODO Diego Debug
    public PlayerInteractions Larron => _larron;
    public Info_Obj_Stall ToolSteal => _objSteal;

    public bool ShowLarron => _larron.IsUnityNull() == false;
    public bool ShowToolSteal => _objSteal.IsUnityNull() == false;

    protected void Awake()
    {
        if (_brain is PnjVenteBrain brain)
            _pnj = brain;
    }

    protected override void FixedUpdate()
    {
        CompletedTimer(() =>
        {
            _larron = null;
            _pnj.SetLarron(Larron);
        });
    }

    public void ClearToolSteal()
    {
        _objSteal = null;
        _objSteal = null;
    }

    protected override void OnTriggerEnter(Collider other)
    {
        if (_pnj.HaveElementSteal == false) return;

        if (other.CompareTag("Larron") && other.TryGetComponent(out _larron))
        {
            _pnj.SetLarron(Larron);

            _timer.ClearTimer();
        }

        if (other.TryGetComponent(out Info_Obj_Stall obj) && obj.ObjectIsSteal)
        {
            _objSteal = obj;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (_pnj.HaveElementSteal == false) return;

        if (other.CompareTag("Larron") && other.TryGetComponent(out _larron))
        {
            _timer.RestartTimer(5f);
        }

        if (other.TryGetComponent(out Info_Obj_Stall tool) && tool.ObjectIsSteal)
        {
        }
    }
}
