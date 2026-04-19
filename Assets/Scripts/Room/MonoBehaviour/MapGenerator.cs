using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapGenerator : MonoBehaviour
{
    [Header(header:"��ͼ���ñ�")]
    public MapConfigSO mapConfig;
    [Header(header: "��ͼ����")]
    public MapLayoutSO mapLayout;
    [Header(header:"Ԥ����")]
    public Room roomPrefab;
    public LineRenderer linePrefab;

    private float screenHeight;
    private float screenWidth;
    private float columnWidth;
    private Vector3 generatePoint;
    public float border;

    private List<Room> rooms=new();
    private List<LineRenderer> lines = new();
    public List<RoomDataSO> roomDataList = new();
    private Dictionary<RoomType, RoomDataSO> roomDataDict = new();

    private void Awake()
    {
        screenHeight = Camera.main.orthographicSize * 2;
        screenWidth = screenHeight * Camera.main.aspect;
        columnWidth = screenWidth / (mapConfig.roomBlueprints.Count + 1);

        foreach(var roomData in roomDataList)
        {
            roomDataDict.Add(roomData.roomType, roomData);
        }
    }

    //private void Start()
    //{
    //  CreateMap();
    //}

    private void OnEnable()
    {
        if (mapLayout.mapRoomDataList.Count > 0)
            LoadMap();
        else
            CreateMap();
    }
    public void CreateMap()
    {
        //����ǰһ�з����б�
        List<Room> previousColumnRooms = new();
        for (int column = 0; column < mapConfig.roomBlueprints.Count; column++)
        {
            var blueprint = mapConfig.roomBlueprints[column];
            var amount = UnityEngine.Random.Range(blueprint.min, blueprint.max);
            var startHeight = screenHeight / 2 - screenHeight / (amount + 1);
            generatePoint = new Vector3(-screenWidth / 2 + border + columnWidth * column, startHeight,z:0);
            var newPositioon = generatePoint;
            //������ǰ�е����з����������ɷ���
            List<Room> currentColumnRooms = new();
           

            var roomGapY = screenHeight / (amount + 1);

            //ѭ����ǰ�е����з��������������ɷ���
            for(int i = 0; i < amount; i++)
            {
                //�ж�Ϊ���һ�У�BOSS����
                if (column == mapConfig.roomBlueprints.Count - 1)
                {
                    newPositioon.x = screenWidth / 2 - border * 2;
                }
                else if (column != 0)
                {
                    newPositioon.x = generatePoint.x + UnityEngine.Random.Range(-border / 2, border / 2);
                }
                newPositioon.y = startHeight - roomGapY * i;
                //���ɷ���
                var room = Instantiate(roomPrefab,newPositioon,Quaternion.identity, transform);
                RoomType newType = GetRandomRoomType(mapConfig.roomBlueprints[column].roomType);

                //����ֻ�е�һ�з�����Խ�������������
                if (column == 0)
                    room.roomState = RoomState.Attainable;
                else
                    room.roomState = RoomState.Locked;

                RoomDataSO roomData = GetRoomData(newType);
                if (roomData != null)
                {
                    room.SetupRoom(column, i, roomData);
                    rooms.Add(room);
                    currentColumnRooms.Add(room);
                }
                else
                {
                    Debug.LogError($"No room data found for room type: {newType}");
                    Destroy(room.gameObject);
                }
            }
            //�жϵ�ǰ���Ƿ�Ϊ��һ�У�������������ӵ���һ��
            if (previousColumnRooms.Count > 0)
            {
                //���������б��ķ�������
                CreateConnections(previousColumnRooms, currentColumnRooms);
            }
            previousColumnRooms = currentColumnRooms;
        }
        SaveMap();
    }

    private void CreateConnections(List<Room> column1, List<Room> column2)
    {
        HashSet<Room> connectedColumn2Rooms = new();
        foreach(var room in column1)
        {
            var targetRoom = ConnectToRandomRoom(room, column2,check:false);
            connectedColumn2Rooms.Add(targetRoom);
        }

        //���ȷ��Column2�����з��䶼�����ӵķ���
        foreach(var room in column2)
        {
            if (!connectedColumn2Rooms.Contains(room))
            {
                ConnectToRandomRoom(room, column1,check:true);
            }
        }
    }

    private Room ConnectToRandomRoom(Room room, List<Room> column2,bool check)
    {
        Room targetRoom;
        targetRoom = column2[UnityEngine.Random.Range(minInclusive: 0, column2.Count)];
        if(check)
        {
            targetRoom.linkTo.Add(new(room.column, room.line));
        }
        else
        {
            room.linkTo.Add(new(targetRoom.column, targetRoom.line));
        }

        //��������֮�������
        var line = Instantiate(linePrefab, transform);
        line.SetPosition(index: 0, room.transform.position);
        line.SetPosition(index: 1, targetRoom.transform.position);

        lines.Add(line);
        return targetRoom;
    }



    //�������ɵ�ͼ
    [ContextMenu(itemName:"ReGenerateRoom")]
    public void ReGenerateRoom()
    {
        foreach(var room in rooms)
        {
            Destroy(room.gameObject);
        }
        foreach(var line in lines)
        {
            Destroy(line.gameObject);
        }

        rooms.Clear();
        lines.Clear();
        CreateMap();
    }

    private RoomDataSO GetRoomData(RoomType roomType)
    {
        // 检查是否直接存在该房间类型
        if (roomDataDict.ContainsKey(roomType))
        {
            return roomDataDict[roomType];
        }
        
        // 如果不存在，根据房间类型返回对应的房间数据
        switch (roomType)
        {
            case RoomType.Coronavirus:
                if (roomDataDict.ContainsKey(RoomType.Coronavirus))
                    return roomDataDict[RoomType.Coronavirus];
                break;
            case RoomType.EColi:
                if (roomDataDict.ContainsKey(RoomType.EColi))
                    return roomDataDict[RoomType.EColi];
                break;
            case RoomType.Bacteriophage:
                if (roomDataDict.ContainsKey(RoomType.Bacteriophage))
                    return roomDataDict[RoomType.Bacteriophage];
                break;
            case RoomType.HIV:
                if (roomDataDict.ContainsKey(RoomType.HIV))
                    return roomDataDict[RoomType.HIV];
                break;
            case RoomType.SpecialEvent:
                if (roomDataDict.ContainsKey(RoomType.SpecialEvent))
                    return roomDataDict[RoomType.SpecialEvent];
                break;
        }
        
        // 默认返回字典中的第一个元素，如果字典为空则返回null
        if (roomDataDict.Count > 0)
        {
            foreach (var kvp in roomDataDict)
            {
                return kvp.Value;
            }
        }
        
        return null;
    }

    private RoomType GetRandomRoomType(RoomType flags)
    {
        // 提取所有设置的房间类型
        List<RoomType> availableTypes = new List<RoomType>();
        
        if ((flags & RoomType.Coronavirus) != 0)
            availableTypes.Add(RoomType.Coronavirus);
        if ((flags & RoomType.EColi) != 0)
            availableTypes.Add(RoomType.EColi);
        if ((flags & RoomType.Bacteriophage) != 0)
            availableTypes.Add(RoomType.Bacteriophage);
        if ((flags & RoomType.HIV) != 0)
            availableTypes.Add(RoomType.HIV);
        if ((flags & RoomType.Treasure) != 0)
            availableTypes.Add(RoomType.Treasure);
        if ((flags & RoomType.Shop) != 0)
            availableTypes.Add(RoomType.Shop);
        if ((flags & RoomType.RestRoom) != 0)
            availableTypes.Add(RoomType.RestRoom);
        if ((flags & RoomType.SpecialEvent) != 0)
            availableTypes.Add(RoomType.SpecialEvent);
        
        // 如果没有可用类型，返回默认值
        if (availableTypes.Count == 0)
            return RoomType.MinorEnemy;
        
        // 随机选择一个房间类型
        int randomIndex = UnityEngine.Random.Range(0, availableTypes.Count);
        return availableTypes[randomIndex];
    }

    private void SaveMap()
    {
        mapLayout.mapRoomDataList = new();

        //�������������ɵķ���
        for (int i = 0; i < rooms.Count; i++)
        {
            var room = new MapRoomData()
            {
                posX = rooms[i].transform.position.x,
                posY = rooms[i].transform.position.y,
                colum = rooms[i].column,
                line = rooms[i].line,
                roomData = rooms[i].roomData,
                roomState = rooms[i].roomState,
                linkTo = rooms[i].linkTo
            };
            mapLayout.mapRoomDataList.Add(room);
        }

        mapLayout.linePositionList = new();
        //������������
        for(int i = 0; i < lines.Count; i++)
        {
            var line = new LinePosition()
            {
                startPos = new SerializeVector3(lines[i].GetPosition(index: 0)),
                endPos = new SerializeVector3(lines[i].GetPosition(index: 1)),
            };
            mapLayout.linePositionList.Add(line);
        }
    }

    private void LoadMap()
    {
        //��ȡ�����������ɷ���
        for(int i = 0; i < mapLayout.mapRoomDataList.Count; i++)
        {
            var newPos = new Vector3(mapLayout.mapRoomDataList[i].posX, mapLayout.mapRoomDataList[i].posY, z: 0);
            var newRoom = Instantiate(roomPrefab, newPos, Quaternion.identity, transform);
            newRoom.roomState = mapLayout.mapRoomDataList[i].roomState;
            newRoom.SetupRoom(mapLayout.mapRoomDataList[i].colum, mapLayout.mapRoomDataList[i].line, mapLayout.mapRoomDataList[i].roomData);
            newRoom.linkTo = mapLayout.mapRoomDataList[i].linkTo;
            rooms.Add(newRoom);
        }

        //��ȡ����
        for(int i = 0; i < mapLayout.linePositionList.Count; i++)
        {
            var line = Instantiate(linePrefab, transform);
            line.SetPosition(index: 0, mapLayout.linePositionList[i].startPos.ToVector3());
            line.SetPosition(index: 1, mapLayout.linePositionList[i].endPos.ToVector3());

            lines.Add(line);
        }
    }
}
