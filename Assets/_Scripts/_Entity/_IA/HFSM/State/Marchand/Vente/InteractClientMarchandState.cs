using System;
using UnityEngine;

public class InteractClientMarchandState : InteractClientState
{
    private MarchandBrain _marchand;
    private CivilBrain _client;

    public InteractClientMarchandState(MarchandBrain brain) : base(brain)
    {
        _marchand = brain;
    }

    public override void Start()
    {
        _client = _marchand.Client;
        StartState(
            take: () =>
            {
                _marchand.SetClient(_marchand.Zone.GetClient());
            },


            put: () =>
            {

                _client.Order.Clear();

                _client.CompleteBuy();
            },

            putCondition: () =>
            {
                return _marchand.HaveBag;
            }

        );

        base.Start();
    }

    public override void Update()
    {
        base.Update();
    }
    public override void Exit()
    {
        _marchand.MoveController.SetTarget();

        if (_marchand.HaveOrder && _marchand.Client.ValidateOrder)
        {
            _marchand.Bag.ResetPosBag();

            _marchand.Zone.RemoveClient(_marchand.Client);

            _marchand.SetClient(null);
        }
    }
}
