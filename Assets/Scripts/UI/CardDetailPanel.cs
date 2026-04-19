using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class CardDetailPanel : MonoBehaviour
{
    private VisualElement rootElement;
    private Button backButton;
    private CardDataSO currentCardData;

    private void OnEnable()
    {
        // 每次面板激活时初始化UI
        StartCoroutine(InitializeUI());
    }

    private void OnDisable()
    {
        // 面板禁用时清理事件
        if (backButton != null)
        {
            backButton.clicked -= OnBackButtonClicked;
        }
        backButton = null;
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
        backButton = rootElement.Q<Button>("BackButton");
        if (backButton != null)
        {
            // 确保先移除旧的事件监听器，再添加新的
            backButton.clicked -= OnBackButtonClicked;
            backButton.clicked += OnBackButtonClicked;
            Debug.Log("Back button found and click event registered");
        }
        else
        {
            Debug.LogError("Back button not found");
        }
        
        // 如果有当前卡牌数据，重新显示详情
        if (currentCardData != null)
        {
            SetCardData(currentCardData);
        }
    }

    private void OnBackButtonClicked()
    {
        Debug.Log("Back button clicked");
        
        // 关闭卡牌详情面板，返回卡牌图鉴
        if (UIManager.Instance != null)
        {
            Debug.Log("Closing CardDetailPanel");
            UIManager.Instance.CloseCardDetailPanel();
        }
        else
        {
            Debug.LogError("UIManager.Instance not found");
        }
    }

    /// <summary>
    /// 设置卡牌详情数据
    /// </summary>
    /// <param name="cardData">卡牌数据</param>
    public void SetCardData(CardDataSO cardData)
    {
        // 存储当前卡牌数据
        currentCardData = cardData;
        
        if (rootElement == null)
        {
            rootElement = GetComponent<UIDocument>().rootVisualElement;
            if (rootElement == null)
            {
                Debug.LogError("Root element not found");
                return;
            }
        }
        
        // 获取卡牌详情数据
        CardDetailSO cardDetail = null;
        if (CardDetailManager.Instance != null)
        {
            cardDetail = CardDetailManager.Instance.GetCardDetail(cardData.cardName);
        }
        
        // 设置卡牌图片
        VisualElement cardImage = rootElement.Q<VisualElement>("card");
        if (cardImage != null)
        {
            if (cardDetail != null && cardDetail.cardImage != null)
            {
                cardImage.style.backgroundImage = new StyleBackground(cardDetail.cardImage);
            }
            else if (cardData.cardImage != null)
            {
                cardImage.style.backgroundImage = new StyleBackground(cardData.cardImage);
            }
        }
        
        // 设置生物学相关图片
        VisualElement biologyImage = rootElement.Q<VisualElement>("real");
        if (biologyImage != null && cardDetail != null && cardDetail.biologyImage != null)
        {
            biologyImage.style.backgroundImage = new StyleBackground(cardDetail.biologyImage);
        }
        
        // 设置标题
        Label titleLabel = rootElement.Q<Label>("title");
        if (titleLabel != null)
        {
            if (cardDetail != null && !string.IsNullOrEmpty(cardDetail.title))
            {
                titleLabel.text = cardDetail.title;
            }
            else
            {
                titleLabel.text = cardData.cardName;
            }
        }
        
        // 设置游戏效果介绍
        Label effectLabel = rootElement.Q<Label>("effect");
        if (effectLabel != null)
        {
            if (cardDetail != null && !string.IsNullOrEmpty(cardDetail.gameEffect))
            {
                effectLabel.text = cardDetail.gameEffect;
            }
            else
            {
                effectLabel.text = cardData.description;
            }
        }
        
        // 设置真实生物知识
        Label knowledgeLabel = rootElement.Q<Label>("knowledge");
        if (knowledgeLabel != null && cardDetail != null && !string.IsNullOrEmpty(cardDetail.biologyKnowledge))
        {
            knowledgeLabel.text = cardDetail.biologyKnowledge;
        }
    }
}