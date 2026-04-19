using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class EventPanel : MonoBehaviour
{
    private VisualElement rootElement;
    private Button option1Button;
    private Button option2Button;
    private SpecialEventRoomDataSO currentEventData;

    private void OnEnable()
    {
        StartCoroutine(InitializeUI());
    }

    private IEnumerator InitializeUI()
    {
        yield return null; // 等待一帧，确保UI元素完全加载
        
        rootElement = GetComponent<UIDocument>().rootVisualElement;
        if (rootElement == null)
        {
            Debug.LogError("Root element not found");
            yield break;
        }
        
        // 查找选项按钮
        option1Button = rootElement.Q<Button>("item1");
        option2Button = rootElement.Q<Button>("item2");
        
        if (option1Button != null)
        {
            option1Button.clicked -= OnOption1Clicked;
            option1Button.clicked += OnOption1Clicked;
        }
        
        if (option2Button != null)
        {
            option2Button.clicked -= OnOption2Clicked;
            option2Button.clicked += OnOption2Clicked;
        }
        
        // 如果有当前事件数据，重新显示详情
        if (currentEventData != null)
        {
            SetEventData(currentEventData);
        }
    }

    public void SetEventData(SpecialEventRoomDataSO eventData)
    {
        currentEventData = eventData;
        
        if (rootElement == null)
        {
            rootElement = GetComponent<UIDocument>().rootVisualElement;
            if (rootElement == null)
            {
                Debug.LogError("Root element not found");
                return;
            }
        }
        
        // 设置事件图片
        VisualElement eventImage = rootElement.Q<VisualElement>("picture");
        if (eventImage != null && eventData.eventImage != null)
        {
            eventImage.style.backgroundImage = new StyleBackground(eventData.eventImage);
        }
        
        // 设置标题
        Label titleLabel = rootElement.Q<Label>("title");
        if (titleLabel != null)
        {
            titleLabel.text = eventData.eventTitle;
        }
        
        // 设置事件内容
        Label contentLabel = rootElement.Q<Label>("effect");
        if (contentLabel != null)
        {
            contentLabel.text = eventData.eventDescription;
        }
        
        // 设置选项按钮
        if (option1Button != null)
        {
            option1Button.text = eventData.option1Text;
        }
        
        if (option2Button != null)
        {
            option2Button.text = eventData.option2Text;
        }
    }

    private void OnOption1Clicked()
    {
        if (currentEventData != null && currentEventData.option1Effect != null)
        {
            currentEventData.option1Effect.Execute();
            // 处理选项后的逻辑，如返回地图
            ReturnToMap();
        }
    }

    private void OnOption2Clicked()
    {
        if (currentEventData != null && currentEventData.option2Effect != null)
        {
            currentEventData.option2Effect.Execute();
            // 处理选项后的逻辑，如返回地图
            ReturnToMap();
        }
    }

    private void ReturnToMap()
    {
        // 调用SceneLoadManager返回地图
        SceneLoadManager sceneLoadManager = FindFirstObjectByType<SceneLoadManager>();
        if (sceneLoadManager != null)
        {
            sceneLoadManager.LoadMap();
        }
    }
}