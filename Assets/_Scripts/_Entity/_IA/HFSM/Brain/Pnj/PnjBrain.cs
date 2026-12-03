using System.Collections.Generic;
using UnityEngine;

public enum TYPE
{
    Man,
    Woman
}

public class PnjBrain : IABrain
{
    [Header("Pnj")]
    [SerializeField] private TYPE _type;
    [SerializeField] private AnimatorControler _animatorControler;
    [SerializeField] private MoveIAController _moveController;
    [SerializeField] private RotateIAController _rotateController;

    public TYPE Type => _type;


    public AnimatorControler AnimatorControler => _animatorControler;
    public MoveIAController MoveController => _moveController;
    public RotateIAController RotateController => _rotateController;

    protected override void Awake()
    {
        base.Awake();
    }
}
