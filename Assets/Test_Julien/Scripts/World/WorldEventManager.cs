// TODO remove script
using System.Collections.Generic;
using UnityEngine;

public class WorldEventManager : MonoBehaviour
{
    private static List<WorldEventZone> _activeEvents = new List<WorldEventZone>();

    public static void RegisterEvent(WorldEventZone zone)
    {
        if (zone == null)
        {
            return;
        }

        _activeEvents.Add(zone);

        Debug.Log($"[WorldEventManager] Event registered: {zone.GetEventType()} | Total: {_activeEvents.Count}");
    }

    public static void UnregisterEvent(WorldEventZone zone)
    {
        if (zone == null)
        {
            return;
        }

        _activeEvents.Remove(zone);

        Debug.Log($"[WorldEventManager] Event removed: {zone.GetEventType()} | Total: {_activeEvents.Count}");
    }

    public static List<WorldEventZone> GetActiveEvents()
    {
        return _activeEvents;
    }
}