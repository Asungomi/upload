using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;

public class SceneLoadManager : MonoBehaviour
{
    private AssetReference currentScene;
    public AssetReference map;
    public AssetReference menu;
    private Vector2Int currentRoomVector;
    private Room currentRoom;
    [Header(header: "�㲥")]
    public ObjectEventSO afterRoomLoadedEvent;
    public ObjectEventSO updateRoomEvent;

    private void Awake()
    {
        currentRoomVector = Vector2Int.one * -1;
        LoadMenu();
    }


    /// <summary>
    /// 加载房间事件响应
    /// </summary>
    /// <param name="data"></param>
    public async void OnLoadRoomEvent(object data)
    {
        if(data is Room)
        {
            currentRoom = data as Room;
            var currentData = currentRoom.roomData;
            currentRoomVector = new(currentRoom.column, currentRoom.line);
            //Debug.Log(currentData.roomType);

            currentScene = currentData.sceneToLoad;
        }

        await UnloadSceneTask();
        //加载场景
        await LoadSceneTask();
        
        // 对于特殊事件房间，设置事件数据
        if (currentRoom != null && currentRoom.roomData is SpecialEventRoomDataSO)
        {
            EventManager eventManager = FindFirstObjectByType<EventManager>();
            if (eventManager != null)
            {
                eventManager.currentRoomData = currentRoom.roomData as SpecialEventRoomDataSO;
            }
        }
        
        afterRoomLoadedEvent.RaiseEvent(currentRoom, this);
    }

    /// <summary>
    /// �첽�������س���
    /// </summary>
    /// <returns></returns>
    private async Awaitable LoadSceneTask()
    {
        var s = currentScene.LoadSceneAsync(LoadSceneMode.Additive);
        await s.Task;
        if (s.Status == AsyncOperationStatus.Succeeded)
        {
            SceneManager.SetActiveScene(s.Result.Scene);
        }
    }

    private async Awaitable UnloadSceneTask()
    {
        await Awaitable.WaitForSecondsAsync(0.45f);
        await SceneManager.UnloadSceneAsync(SceneManager.GetActiveScene());
    }

    ///<summary>
    ///�������ط�����¼�����
    ///</summary>
    public async void LoadMap()
    {
        await UnloadSceneTask();
        if(currentRoomVector != Vector2.one * -1)
        {
            updateRoomEvent.RaiseEvent(currentRoomVector, this);
        }

        currentScene = map;
        await LoadSceneTask();
    }
    public async void LoadMenu()
    {
        if(currentScene !=null)
            await UnloadSceneTask();
        currentScene = menu;
        await LoadSceneTask();
    }
}
