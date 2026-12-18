using System;
using System.Collections.Generic;
using UnityEngine;

// Announces "something happened" to every registered listener 
[CreateAssetMenu(fileName = "NewGameEvent", menuName = "Grapple/Game Event")]
public class GameEventSO : ScriptableObject
{
    List<Action> listeners = new List<Action>();

    public void Raise()
    {
        for (int i = listeners.Count - 1; i >= 0; i--)
            listeners[i]();
    }

    public void RegisterListener(Action listener)
    {
        if (!listeners.Contains(listener))
            listeners.Add(listener);
    }

    public void UnregisterListener(Action listener)
    {
        listeners.Remove(listener);
    }
}
