using UnityEngine;

public class EventManager : MonoBehaviour
{
    public EventPanel eventPanel;
    public SpecialEventRoomDataSO currentRoomData;

    private void Start()
    {
        if (currentRoomData != null)
        {
            if (eventPanel == null)
            {
                eventPanel = FindFirstObjectByType<EventPanel>();
            }
            if (eventPanel != null)
            {
                eventPanel.SetEventData(currentRoomData);
            }
        }
    }
}