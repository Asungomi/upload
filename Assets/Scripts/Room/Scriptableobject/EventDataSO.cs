using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewEventData", menuName = "Game Data/Event Data")]
public class EventDataSO : ScriptableObject
{
    public string eventId;
    public string title;
    [TextArea]
    public string description;
    public Sprite eventImage;
    public List<EventOption> options;
}

[System.Serializable]
public class EventOption
{
    public string text;
    public EventSystem.EventEffect effect;
}