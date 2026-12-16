using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewGameEvent", menuName = "Modular Assets/Game Event")]
public class MazeEscapeEvent : ScriptableObject
{
    private readonly List<MazeEscapeEventListener> _listeners = new List<MazeEscapeEventListener>();

    [ContextMenu("Raise")]
    public void Raise()
    {
        for (int i = _listeners.Count - 1; i >= 0; i--)
        {
            _listeners[i].OnEventRaised();
        }
    }

    public void RegisterListener(MazeEscapeEventListener listener)
    {
        if (!_listeners.Contains(listener))
        {
            _listeners.Add(listener);
        }
    }

    public void UnregisterListener(MazeEscapeEventListener listener)
    {
        if (_listeners.Contains(listener))
        {
            _listeners.Remove(listener);
        }
    }
}
