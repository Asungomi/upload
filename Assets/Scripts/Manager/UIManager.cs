using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    
    [Header(header: "���")]
    public GameObject gameplayPanel;
    public GameObject gameWinPanel;
    public GameObject gameOverPanel;
    public GameObject pickCardPanel;
    public GameObject restRoomPanel;
    public GameObject cardLibraryPanel;
    public GameObject cardDetailPanel;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void OnLoadRoomEvent(object data)
    {
        Room currentRoom = (Room)data;
        switch (currentRoom.roomData.roomType)
        {
            case RoomType.MinorEnemy:
            case RoomType.EliteEnemy:
            case RoomType.Boss:
            case RoomType.Coronavirus:
            case RoomType.EColi:
            case RoomType.Bacteriophage:
            case RoomType.HIV:
                gameplayPanel.SetActive(true);
                break;
            case RoomType.Shop:
                break;
            case RoomType.Treasure:
                break;
            case RoomType.RestRoom:
                restRoomPanel.SetActive(true);
                break;
        }
    }

    /// <summary>
    /// loadmap Event / load menu
    /// </summary>
    public void HideAllPanels()
    {
        if (gameplayPanel != null) gameplayPanel.SetActive(false);
        if (gameWinPanel != null) gameWinPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (restRoomPanel != null) restRoomPanel.SetActive(false);
        if (cardLibraryPanel != null) cardLibraryPanel.SetActive(false);
    }

    public void OnGameWinEvent()
    {
        if (gameplayPanel != null) gameplayPanel.SetActive(false);
        if (gameWinPanel != null) gameWinPanel.SetActive(true);

    }

    public void OnGaameOverEvent()
    {
        if (gameplayPanel != null) gameplayPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    public void OnPickCardEvent()
    {
        if (pickCardPanel != null) pickCardPanel.SetActive(true);
    }

    public void OnFinishPickCardEvent()
    {
        if (pickCardPanel != null) pickCardPanel.SetActive(false);
    }

    public void OpenCardLibraryPanel()
    {
        // 直接显示卡牌图鉴面板，不隐藏其他面板
        if (cardLibraryPanel != null) cardLibraryPanel.SetActive(true);
    }

    public void CloseCardLibraryPanel()
    {
        if (cardLibraryPanel != null) cardLibraryPanel.SetActive(false);
    }

    public void OpenCardDetailPanel()
    {
        // 显示卡牌详情面板，保持图鉴面板可见
        if (cardDetailPanel != null) cardDetailPanel.SetActive(true);
    }

    public void CloseCardDetailPanel()
    {
        // 隐藏卡牌详情面板
        if (cardDetailPanel != null) cardDetailPanel.SetActive(false);
    }
}
