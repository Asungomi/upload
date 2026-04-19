using UnityEngine;
using UnityEngine.AddressableAssets;

[CreateAssetMenu(fileName = "SpecialEventRoomData", menuName = "Map/SpecialEventRoomData")]
public class SpecialEventRoomDataSO : RoomDataSO
{
    public Sprite eventImage;
    public string eventTitle;
    [TextArea]
    public string eventDescription;
    public string option1Text;
    public EventSystem.EventEffect option1Effect;
    public string option2Text;
    public EventSystem.EventEffect option2Effect;
}