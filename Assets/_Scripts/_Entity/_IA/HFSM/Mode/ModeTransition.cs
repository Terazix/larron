using System;
using System.Collections.Generic;
using System.Linq;

public static class ModeTransition
{
    public static void TryModeTransition(IABrain Brain, Dictionary<Type, List<Transition>> ModesTransition, Dictionary<Type, Mode> Modes, object obj)
    {
        foreach (var item in ModesTransition)
        {
            if (item.Key == obj.GetType()) continue;

            foreach (Transition stateTransition in item.Value)
            {
                if (stateTransition.ValideConditions(Brain))
                {
                    Brain.ChangeMode(GetModeByType(item.Key, Modes));
                    return;
                }
            }
        }
    }

    public static Mode GetModeByType(Type type, Dictionary<Type, Mode> Modes)
    {
        if (Modes.TryGetValue(type, out var mode))
            return mode;

        return null;
    }


    public static void AddModeTransition<T>(IABrain Brain, Dictionary<Type, List<Transition>> ModesTransition, Dictionary<Type, Mode> Modes, Transition transition) where T : Mode
    {
        Type current = typeof(T);

        if (ModesTransition.ContainsKey(current) == false)
        {
            ModesTransition[current] = new();

            Mode mode = (Mode)Activator.CreateInstance(current, new object[] { Brain });

            Modes[current] = mode;
        }

        ChangePriorityOfTransition(ModesTransition[current], transition);

        ModesTransition[current].Add(transition);
    }


    public static void ChangePriorityOfTransition(List<Transition> transition, Transition next)
    {
        transition.Sort();

        HashSet<int> prioritys = new HashSet<int>(transition.Select(t => t.Priority));

        while (prioritys.Contains(next.Priority))
        {
            next.SetPriority(next.Priority + 1);
        }
    }
}