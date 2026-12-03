// TODO remove script
using UnityEngine;

public class DebugWorldEventsViewer : MonoBehaviour
{
    [ContextMenu("Print Active Events")]
    public void PrintActiveEvents()
    {
        var events = WorldEventManager.GetActiveEvents();

        Debug.Log($"===== ACTIVE EVENTS ({events.Count}) =====");

        for (int i = 0; i < events.Count; i++)
        {
            Debug.Log(events[i].GetEventType() + " | " + events[i].GetActionType() + " at " + events[i].transform.position);
        }
    }
}