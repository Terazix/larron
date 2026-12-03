using System;
using UnityEngine;

public class InteractClientForgeronState : InteractClientState
{
    private ForgeronBrain _forgeron;
    private CivilBrain _client;

    public InteractClientForgeronState(ForgeronBrain brain) : base(brain)
    {
        _forgeron = brain;
    }

    public override void Start()
    {
        _client = _forgeron.Client;
        Debug.Log("Start " + GetType().Name);
        StartState(
            take: () =>
            {
                Debug.Log("Recup Client");
                _forgeron.SetClient(_forgeron.Zone.GetClient());
            },


            put: () =>
            {
                Debug.Log("Client Recup Tool");
                //_client.RecupObj(_forgeron.Tool);
                _forgeron.Tool.ClearTool();
                _client.CompleteBuy();
            },

            putCondition: () =>
            {
                return _forgeron.HaveToolForClient();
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
        if (_client != null && _client.ValidateOrder)
        {
            _forgeron.Zone.RemoveClient(_client);

            _forgeron.SetClient(null);
        }
    }
}
