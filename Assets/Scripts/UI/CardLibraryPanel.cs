using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Sprites;
using UnityEditor;
using TMPro;

public class CardLibraryPanel : MonoBehaviour
{
    private VisualElement rootElement;
    private Button backButton;
    private VisualElement cardGrid;
    private CardManager cardManager;
    private ScrollView scrollView;

    private void OnEnable()
    {
        // 每次面板激活时重新初始化UI
        Debug.Log("CardLibraryPanel enabled");
        StartCoroutine(InitializeUI());
    }

    private void OnDisable()
    {
        // 面板禁用时清理事件
        if (backButton != null)
        {
            backButton.clicked -= OnBackButtonClicked;
            Debug.Log("Back button click event unregistered");
        }
        backButton = null;
        
        // 清理卡牌网格
        if (cardGrid != null)
        {
            cardGrid.Clear();
        }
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
        
        // 查找返回按钮
        var allButtons = rootElement.Query<Button>().ToList();
        Debug.Log("Found " + allButtons.Count + " buttons in total");
        
        for (int i = 0; i < allButtons.Count; i++)
        {
            var button = allButtons[i];
            Debug.Log("Button " + i + ": " + button.name + ", text: " + button.text);
            
            // 查找文本为"返回"的按钮
            if (button.text == "返回")
            {
                backButton = button;
                // 确保先移除旧的事件监听器，再添加新的
                backButton.clicked -= OnBackButtonClicked;
                backButton.clicked += OnBackButtonClicked;
                Debug.Log("Back button found and click event registered");
                break;
            }
        }
        
        if (backButton == null)
        {
            Debug.LogError("Back button not found by text");
        }
        
        // 创建或查找ScrollView
        scrollView = rootElement.Q<ScrollView>();
        if (scrollView == null)
        {
            Debug.Log("ScrollView not found, creating new one");
            scrollView = new ScrollView(ScrollViewMode.Vertical); // 只启用垂直滚动
            scrollView.name = "CardScrollView";
            scrollView.style.flexGrow = 1;
            scrollView.style.position = Position.Absolute;
            scrollView.style.top = 100;
            scrollView.style.left = 0;
            scrollView.style.right = 0;
            scrollView.style.bottom = 50;
            scrollView.horizontalScrollerVisibility = ScrollerVisibility.Hidden; // 隐藏横向滚动条
            scrollView.verticalScrollerVisibility = ScrollerVisibility.Auto; // 自动显示垂直滚动条
            rootElement.Add(scrollView);
        }
        else
        {
            Debug.Log("ScrollView found");
            scrollView.mode = ScrollViewMode.Vertical; // 只启用垂直滚动
            scrollView.horizontalScrollerVisibility = ScrollerVisibility.Hidden; // 隐藏横向滚动条
            scrollView.verticalScrollerVisibility = ScrollerVisibility.Auto; // 自动显示垂直滚动条
        }
        
        // 创建或查找卡牌网格
        cardGrid = scrollView.Q<VisualElement>("CardGrid");
        if (cardGrid == null)
        {
            Debug.Log("CardGrid not found, creating new one");
            cardGrid = new VisualElement();
            cardGrid.name = "CardGrid";
            cardGrid.style.position = Position.Relative;
            cardGrid.style.width = 1920;
            cardGrid.style.height = 1200; // 设置足够的高度以容纳所有卡牌
            scrollView.Add(cardGrid);
        }
        else
        {
            Debug.Log("CardGrid found");
        }
        
        // 获取CardManager实例
        cardManager = UnityEngine.Object.FindFirstObjectByType<CardManager>();
        if (cardManager == null)
        {
            Debug.LogError("CardManager not found");
            yield break;
        }
        
        // 等待CardManager加载完成卡牌数据
        yield return new WaitUntil(() => cardManager != null && cardManager.cardDataList != null && cardManager.cardDataList.Count > 0);
        
        Debug.Log("Card data loaded, count: " + cardManager.cardDataList.Count);
        
        // 初始化卡牌图鉴内容
        InitializeCardLibrary();
    }

    private void OnBackButtonClicked()
    {
        Debug.Log("Back button clicked");
        
        // 直接关闭卡牌图鉴面板，返回主菜单
        if (UIManager.Instance != null)
        {
            Debug.Log("Closing CardLibraryPanel");
            UIManager.Instance.CloseCardLibraryPanel();
        }
        else
        {
            Debug.LogError("UIManager.Instance not found");
        }
    }

    private void InitializeCardLibrary()
    {
        // 清空卡牌网格
        cardGrid.Clear();
        
        List<CardDataSO> allItems = new List<CardDataSO>();
        
        // 从CardManager获取所有卡牌数据
        if (cardManager != null && cardManager.cardDataList != null)
        {
            allItems.AddRange(cardManager.cardDataList);
            Debug.Log("Loading " + cardManager.cardDataList.Count + " cards");
        }
        else
        {
            Debug.LogError("No card data available");
        }
        
        // 添加敌人数据
        AddEnemyData(allItems);
        
        // 设置布局参数
        int cardsPerRow = 7;
        int rows = 4;
        int totalItems = Mathf.Min(allItems.Count, cardsPerRow * rows);
        
        // 创建UI元素
        for (int i = 0; i < totalItems; i++)
        {
            CardDataSO itemData = allItems[i];
            CreateCardUI(itemData, i, cardsPerRow);
        }
    }

    private void AddEnemyData(List<CardDataSO> allItems)
    {
        // 创建敌人数据
        // 这里我们使用CardDataSO来存储敌人信息，实际项目中可能需要专门的EnemyDataSO
        CardDataSO bacteriophage = ScriptableObject.CreateInstance<CardDataSO>();
        bacteriophage.cardName = "噬菌体";
        // 加载噬菌体图片
        Debug.Log("Loading bacteriophage image...");
        string bacteriophagePath = "Assets/Art/Biology/噬菌体1.jpg";
        Sprite bacteriophageSprite = AssetDatabase.LoadAssetAtPath<Sprite>(bacteriophagePath);
        if (bacteriophageSprite == null)
        {
            bacteriophagePath = "Assets/Art/Biology/噬菌体1.png";
            bacteriophageSprite = AssetDatabase.LoadAssetAtPath<Sprite>(bacteriophagePath);
        }
        if (bacteriophageSprite != null)
        {
            bacteriophage.cardImage = bacteriophageSprite;
            Debug.Log("Bacteriophage image loaded successfully from: " + bacteriophagePath);
        }
        else
        {
            Debug.LogError("Bacteriophage image not found");
        }
        allItems.Add(bacteriophage);
        
        CardDataSO eColi = ScriptableObject.CreateInstance<CardDataSO>();
        eColi.cardName = "大肠杆菌";
        // 加载大肠杆菌图片
        Debug.Log("Loading E. coli image...");
        string eColiPath = "Assets/Art/Biology/大肠杆菌 1.png";
        Sprite eColiSprite = AssetDatabase.LoadAssetAtPath<Sprite>(eColiPath);
        if (eColiSprite == null)
        {
            eColiPath = "Assets/Art/Biology/大肠杆菌.png";
            eColiSprite = AssetDatabase.LoadAssetAtPath<Sprite>(eColiPath);
        }
        if (eColiSprite != null)
        {
            eColi.cardImage = eColiSprite;
            Debug.Log("E. coli image loaded successfully from: " + eColiPath);
        }
        else
        {
            Debug.LogError("E. coli image not found");
        }
        allItems.Add(eColi);
        
        CardDataSO coronavirus = ScriptableObject.CreateInstance<CardDataSO>();
        coronavirus.cardName = "新冠";
        // 加载新冠图片
        Debug.Log("Loading coronavirus image...");
        string coronavirusPath = "Assets/Art/Biology/新冠1.jpg";
        Sprite coronavirusSprite = AssetDatabase.LoadAssetAtPath<Sprite>(coronavirusPath);
        if (coronavirusSprite == null)
        {
            coronavirusPath = "Assets/Art/Biology/新冠病毒.png";
            coronavirusSprite = AssetDatabase.LoadAssetAtPath<Sprite>(coronavirusPath);
        }
        if (coronavirusSprite != null)
        {
            coronavirus.cardImage = coronavirusSprite;
            Debug.Log("Coronavirus image loaded successfully from: " + coronavirusPath);
        }
        else
        {
            Debug.LogError("Coronavirus image not found");
        }
        allItems.Add(coronavirus);
        
        CardDataSO hiv = ScriptableObject.CreateInstance<CardDataSO>();
        hiv.cardName = "HIV";
        // 加载HIV图片
        Debug.Log("Loading HIV image...");
        string hivPath = "Assets/Art/Biology/HIV1.jpg";
        Sprite hivSprite = AssetDatabase.LoadAssetAtPath<Sprite>(hivPath);
        if (hivSprite == null)
        {
            hivPath = "Assets/Art/Biology/HIV.png";
            hivSprite = AssetDatabase.LoadAssetAtPath<Sprite>(hivPath);
        }
        if (hivSprite != null)
        {
            hiv.cardImage = hivSprite;
            Debug.Log("HIV image loaded successfully from: " + hivPath);
        }
        else
        {
            Debug.LogError("HIV image not found");
        }
        allItems.Add(hiv);
        
        Debug.Log("Added 4 enemy items");
    }

    /// <summary>
    /// 处理卡牌点击事件
    /// </summary>
    /// <param name="cardData">点击的卡牌数据</param>
    private void OnCardClicked(CardDataSO cardData)
    {
        Debug.Log("Card clicked: " + cardData.cardName);
        
        // 打开卡牌详情面板
        if (UIManager.Instance != null)
        {
            UIManager.Instance.OpenCardDetailPanel();
            
            // 设置卡牌详情数据
            CardDetailPanel cardDetailPanel = UIManager.Instance.cardDetailPanel.GetComponent<CardDetailPanel>();
            if (cardDetailPanel != null)
            {
                cardDetailPanel.SetCardData(cardData);
            }
            else
            {
                Debug.LogError("CardDetailPanel component not found");
            }
        }
        else
        {
            Debug.LogError("UIManager.Instance not found");
        }
    }

    private void CreateCardUI(CardDataSO cardData, int index, int cardsPerRow)
    {
        // 创建卡牌容器
        VisualElement cardContainer = new VisualElement();
        cardContainer.name = "CardContainer" + index;
        cardContainer.style.width = 240; // 调整为更大的尺寸
        cardContainer.style.height = 280; // 调整为更大的尺寸
        
        // 计算位置
        int row = index / cardsPerRow;
        int col = index % cardsPerRow;
        float x = 36 + col * (240 + 20); // 36是左边距，20是间距
        float y = 14 + row * (280 + 20); // 14是上边距，20是间距
        
        cardContainer.style.position = Position.Absolute;
        cardContainer.style.left = x;
        cardContainer.style.top = y;
        
        // 创建卡牌按钮
        Button cardButton = new Button();
        cardButton.AddToClassList("turnButton");
        cardButton.style.width = 220; // 调整按钮大小
        cardButton.style.height = 220; // 调整按钮大小
        cardButton.style.position = Position.Absolute;
        cardButton.style.top = 0;
        cardButton.style.left = 10;
        
        // 设置卡牌图片
        if (cardData.cardImage != null)
        {
            cardButton.style.backgroundImage = new StyleBackground(cardData.cardImage);
        }
        else
        {
            // 如果没有图片，显示一个占位符
            cardButton.style.backgroundColor = new StyleColor(new Color(0.3f, 0.3f, 0.3f));
            Label placeholder = new Label("无图片");
            placeholder.style.color = Color.white;
            placeholder.style.unityTextAlign = TextAnchor.MiddleCenter;
            cardButton.Add(placeholder);
        }
        
        // 添加点击事件
        cardButton.clicked += () => OnCardClicked(cardData);
        
        // 只添加卡牌按钮，不显示文字
        cardContainer.Add(cardButton);
        
        // 添加容器到网格
        cardGrid.Add(cardContainer);
        
        Debug.Log("Created UI for: " + cardData.cardName);
    }
}
