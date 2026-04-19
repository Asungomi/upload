using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class MenuPanel : MonoBehaviour
{
    private VisualElement rootElement;
    private Button newGameButton, quitGameButton, cardLibraryButton;
    public ObjectEventSO newGameEvent;
    private void OnEnable()
    {
        var uiDocument = GetComponent<UIDocument>();
        if (uiDocument != null)
        {
            rootElement = uiDocument.rootVisualElement;
            if (rootElement != null)
            {
                newGameButton = rootElement.Q<Button>("NewGameButton");
                quitGameButton = rootElement.Q<Button>("QuitGameButton");
                cardLibraryButton = rootElement.Q<Button>("CardLibraryButton");

                if (newGameButton != null)
                {
                    newGameButton.clicked += OnNewGameButtonClicked;
                }
                if (quitGameButton != null)
                {
                    quitGameButton.clicked += OnQuitButtonClicked;
                }
                if (cardLibraryButton != null)
                {
                    cardLibraryButton.clicked += OnCardLibraryButtonClicked;
                }
            }
        }
    }

    private void OnQuitButtonClicked() => Application.Quit();
    

    private void OnNewGameButtonClicked()
    {
        newGameEvent.RaiseEvent(null, this);
    }

    private void OnCardLibraryButtonClicked()
    {
        // 直接显示卡牌图鉴面板，主菜单保持存在但层级在下方
        UIManager.Instance.OpenCardLibraryPanel();
    }
}
