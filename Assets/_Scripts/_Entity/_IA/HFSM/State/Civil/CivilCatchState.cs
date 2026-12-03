using UnityEngine;

public class CivilCatchState : CatchState
{
    private CivilBrain _civil;

    TimeSystem _time = new();

    public CivilCatchState(CivilBrain brain) : base(brain)
    {
        _civil = brain;
    }

    public override void Start()
    {
        Debug.Log("Start " + GetType().Name);
        base.Start();

        _timer.StartTimer();


        Cage cage = (SavingLocal.Instance.LocalSave.LarronData.AreaLarron.Equals("Village")) ? _civil.CageVillage : _civil.CageMarket;

        _civil.SetCage(cage);

        StartCatchCage<CivilChaseState>(() =>
        {
            _civil.Larron.LooseObj();
        },

        escape: () =>
        {
            _civil.LarronNotCatch();
        },

        _catch: () =>
        {
            _civil.StopMoving();
            _time.RestartTimer(3f);
            _pnj.Cage.ActiveCage();
        });

        _pnj.CatchLarron();
    }

    public override void Update()
    {
        if (_time.HaveCompletedTimer())
        {
            _pnj.SetCanPassToPrevious(true);
        }
        else if (_pnj.Mimique.Display.IsPlayingMimique == false)
        {
            _pnj.Mimique?.TriggerMimique(MimiqueType.Angry);

            // TODO Cédric : c'est pas la la colère ...
            SoundSystem.Instance.PlaySound("Homme_colère", brain.transform.position, SoundSystem.Distance.Close);

        }
    }

    public override void Exit()
    {
        base.Exit();
        _civil.MoveController.SetTarget();
    }
}
