using UnityEngine;
using UnityEngine.VFX;

public class GrowUpAnimalState : IAState
{
    private PoussinBrain _poussin;

    public GrowUpAnimalState(PoussinBrain brain) : base(brain)
    {
        _poussin = brain;
    }

    public override void Start()
    {
        _poussin.MarkGrownUp();
        _poussin.MoveController.StopMovement();
        _poussin.MoveController.SetTarget();
        _poussin.StopSpeed();

        _poussin.Mimique?.TriggerMimique(MimiqueType.Happy);

        GameObject chickenPrefab = _poussin.ChickenPrefab;

        if (chickenPrefab != null)
        {
            Vector3 position = _poussin.transform.position;
            Quaternion rotation = _poussin.transform.rotation;

            GameObject chickenObj = Object.Instantiate(chickenPrefab, position, rotation);

            ChickenBrain chickenBrain = chickenObj.GetComponentInChildren<ChickenBrain>();

            chickenBrain.Agent.enabled = true;

            if (chickenBrain != null && _poussin.FieldArea != null)
            {
                chickenBrain.SetFieldArea(_poussin.FieldArea);
            }

#if UNITY_EDITOR
            if (UnityEditor.Selection.activeGameObject == _poussin.gameObject)
                UnityEditor.Selection.activeGameObject = chickenObj;
#endif
            Object.Instantiate(_poussin.GrowUpEffect, position, rotation);
            Object.Destroy(_poussin.gameObject);

            Debug.Log("GrowUp: Poussin transformed into Chicken");
        }
        else
        {
            Debug.LogWarning("GrowUp: ChickenPrefab is null on PoussinBrain, cannot transform.");
        }
    }

    public override void Update()
    {
    }

    public override void Exit()
    {
    }
}
