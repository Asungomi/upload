using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName ="MapCongigSO",menuName ="Map/MapConfigSO")]
public class MapConfigSO : ScriptableObject
{
    public List<RoomBlueprint> roomBlueprints;
}

[System.Serializable]
public class RoomBlueprint
{
    public int min, max;
    public RoomType roomType;
}