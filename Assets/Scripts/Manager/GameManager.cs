using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header(header: "��ͼ����")]
    public MapLayoutSO mapLayout;

    public List<Enemy> aliveEnemyList=new();

    [Header(header: "�¼��㲥")]
    public ObjectEventSO gameWinEvent;
    public ObjectEventSO gameOverEvent;

    /// <summary>
    /// ���·�����¼���������,���ص�ͼ
    /// </summary>
    /// <param name="roomVector"></param>
    public  void UpdataMapLayoutData(object value)
    {
        var roomVector = (Vector2Int)value;
        if (mapLayout.mapRoomDataList.Count == 0)
            return;
        var currentRoom = mapLayout.mapRoomDataList.Find(r => r.colum == roomVector.x && r.line == roomVector.y);
        currentRoom.roomState = RoomState.Visited;
        //�������ڷ��������
        var sameColumnRooms = mapLayout.mapRoomDataList.FindAll(r => r.colum == currentRoom.colum);

        foreach(var room in sameColumnRooms)
        {
            if (room.line != roomVector.y)
                room.roomState = RoomState.Locked;
        }

        foreach (var link in currentRoom.linkTo)
        {
            var linkedRoom = mapLayout.mapRoomDataList.Find(r => r.colum == link.x && r.line == link.y);
            linkedRoom.roomState = RoomState.Attainable;
        }

        aliveEnemyList.Clear();
    }

    public void OnRoomLoadedEvent(object obj)
    {
        var enemis = FindObjectsByType < Enemy>(FindObjectsInactive.Include, FindObjectsSortMode.None) ;
        foreach(var enemy in enemis)
        {
            aliveEnemyList.Add(enemy);
        }
    }

    /// <summary>
    /// ���������¼�
    /// </summary>
    /// <param name="character"></param>
    public void OnCharacterDeadEvent(object character)
    {
        if(character is Player)
        {
            //����ʧ��֪ͨ
            StartCoroutine(EventDelayAction(gameOverEvent));
        }
        if (character is Boss)
        {
            StartCoroutine(EventDelayAction(gameOverEvent));
        }

        else if (character is Enemy)
        {
            aliveEnemyList.Remove(character as Enemy);
            if (aliveEnemyList.Count == 0)
            {


                //������ʤ֪ͨ
                StartCoroutine(EventDelayAction(gameWinEvent));
            }
        }

        
    }

    IEnumerator EventDelayAction(ObjectEventSO eventSO)
    {
        yield return new WaitForSeconds(1.5f);
        eventSO.RaiseEvent(null, this);
    }

    public void OnNewGameEvent()
    {
        mapLayout.mapRoomDataList.Clear();
        mapLayout.linePositionList.Clear();
    }
}
