using UnityEngine;

public class TestPaysanDebug : MonoBehaviour
{
    [Header("Ransack Test")]
    [SerializeField] private Plantation _targetPlantation;

    [Header("Info")]
    [SerializeField] private PaysanBrain _paysanBrain;

    private void OnEnable()
    {
        Plantation.OnStateChanged += HandleStateChanged;
        Plantation.OnPlantationDestroyed += HandlePlantationDestroyed;
        Plantation.OnWheatDropped += HandleWheatDropped;
    }

    private void OnDisable()
    {
        Plantation.OnStateChanged -= HandleStateChanged;
        Plantation.OnPlantationDestroyed -= HandlePlantationDestroyed;
        Plantation.OnWheatDropped -= HandleWheatDropped;
    }

    // ============================
    // PUBLIC METHODS (for UI Buttons)
    // ============================

    public void OnRansackButton()
    {
        if (_targetPlantation != null)
        {
            Debug.Log($"[TEST] RANSACK on {_targetPlantation.name} (was {_targetPlantation.GetCurrentState()})");
            _targetPlantation.Ransack();
        }
        else
        {
            Debug.LogWarning("[TEST] No target plantation assigned for ransack test");
        }
    }

    public void OnForcePlantButton()
    {
        Plantation[] allPlantations = FindObjectsByType<Plantation>(FindObjectsSortMode.None);

        foreach (Plantation plantation in allPlantations)
        {
            if (plantation.GetCurrentState() == PlantationState.Empty)
            {
                plantation.Plant();
            }
        }

        Debug.Log($"[TEST] Forced {allPlantations.Length} plantations to start planting");
    }

    public void OnInfoButton()
    {
        LogPaysanInfo();
    }

    public void OnPlantationInfoButton()
    {
        LogAllPlantations();
    }

    // ============================
    // EVENTS
    // ============================

    private void HandleStateChanged(Plantation plantation)
    {
        Debug.Log($"[EVENT] OnStateChanged : {plantation.name} -> {plantation.GetCurrentState()}");
    }

    private void HandlePlantationDestroyed(Plantation plantation)
    {
        Debug.Log($"[EVENT] OnPlantationDestroyed : {plantation.name} was ransacked !");
    }

    private void HandleWheatDropped(Plantation plantation)
    {
        Debug.Log($"[EVENT] OnWheatDropped : {plantation.name} dropped on the ground !");
    }

    // ============================
    // DISPLAY HELPERS
    // ============================

    private void LogPaysanInfo()
    {
        if (_paysanBrain == null)
        {
            Debug.LogWarning("[TEST] No PaysanBrain assigned");
            return;
        }

        Plantation currentPlantation = _paysanBrain.GetCurrentPlantation();
        string plantationName = currentPlantation != null ? currentPlantation.name : "None";
        string plantationState = currentPlantation != null ? currentPlantation.GetCurrentState().ToString() : "N/A";

        Debug.Log($"[INFO] Paysan - Tool: {_paysanBrain.GetCurrentTool()}" +
                  $" | Target: {_paysanBrain.GetCurrentTarget()}" +
                  $" | Arrived: {_paysanBrain.GetHasArrived()}" +
                  $" | ActionDone: {_paysanBrain.GetIsActionCompleted()}" +
                  $" | Plantation: {plantationName} ({plantationState})");
    }

    private void LogAllPlantations()
    {
        Plantation[] allPlantations = FindObjectsByType<Plantation>(FindObjectsSortMode.None);

        foreach (Plantation plantation in allPlantations)
        {
            Debug.Log($"[INFO] {plantation.name} : {plantation.GetCurrentState()}" +
                      $" | ActionInProgress: {plantation.GetIsActionInProgress()}");
        }
    }
}
