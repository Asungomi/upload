using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;

public class Room : MonoBehaviour
{
    public int column;
    public int line;
    private SpriteRenderer spriteRenderer;
    public RoomDataSO roomData;
    public RoomState roomState;
    public List<Vector2Int> linkTo = new();

    [Header(header: "�㲥")]
    public ObjectEventSO loadRoomEvent;
    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }
    

    private void OnMouseDown()
    {
        //��������¼�
        //Debug.Log("����˷��䣺" + roomData.roomType);
        if (roomState == RoomState.Attainable)
            loadRoomEvent.RaiseEvent(this, this);
        
    }

    /// <summary>
    /// �ⲿ��������ʱ�������÷���
    /// </summary>
    /// <param name="column"></param>
    /// <param name="line"></param>
    /// <param name="roomData"></param>

    public void SetupRoom(int column,int line,RoomDataSO roomData)
    {
        this.column = column;
        this.line = line;
        this.roomData = roomData;

        if (roomData != null)
        {
            spriteRenderer.sprite = roomData.roomIcon;
        }

        spriteRenderer.color = roomState switch
        {
            RoomState.Locked => new Color(r: 0.5f, g: 0.5f, b: 0.5f, a: 1f),
            RoomState.Visited => new Color(r: 0.5f, g: 0.8f, b: 0.5f, a: 0.5f),
            RoomState.Attainable => Color.white,
            _ => throw new System.NotImplementedException(),
        };
    }
}
