using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using DG.Tweening;

public class CardDeck : MonoBehaviour
{
    
    public CardManager cardManager;
    public CardLayoutManager layoutManager;
    public Vector3 deckPosition;

    private List<CardDataSO> drawDeck = new(); //���ƶ�
    private List<CardDataSO> discardDeck = new(); //���ƶ�
    public List<Card> handCardObjectList = new(); //��ǰ���ƣ�ÿ�غϣ�

    [Header(header: "�¼��㲥")]
    public IntEventSO drawcountEvent;
    public IntEventSO discardCountEvent;
    //TODO:������
    private void Start()
    {
        InitializeDeck();
        //DrawCard(amount:3);
        
    }

    public void InitializeDeck()
    {
        drawDeck.Clear();
        foreach(var entry in cardManager.currentLibrary.cardLibraryList)
        {
            for(int i = 0; i < entry.amount; i++)
            {
                drawDeck.Add(entry.cardData);
            }
        }
        
        ShuffleDeck();
    }

    [ContextMenu("���Գ���")]
    public void TestDrrawCard()
    {
        DrawCard(amount: 1);
    }
    ///<summary>
    ///�¼���������
    ///</summary>
    public void NewTurnDrawCards()
    {
        DrawCard(amount: 4);
    }

    /// <summary>
    /// ����
    /// </summary>
    /// <param name="amount">��ȡ����</param>
    public void DrawCard(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            if (drawDeck.Count == 0)
            {
                foreach(var item in discardDeck)
                {
                    drawDeck.Add(item);
                }
                ShuffleDeck();
            }
            CardDataSO currentCardData = drawDeck[0];
            drawDeck.RemoveAt(index: 0);

            //����UI����
            drawcountEvent.RaiseEvent(drawDeck.Count, this);

            var card = cardManager.GetCardObject().GetComponent<Card>();
            //��ʼ��
            card.Init(currentCardData);
            card.transform.position = deckPosition;
            handCardObjectList.Add(card);
            var delay = i * 0.2f;
            SetCardLayout(delay);
        }

        
    }

    /// <summary>
    /// ���ÿ��Ʋ���
    /// </summary>
    /// <param name="delay"></param>
    public void SetCardLayout(float delay)
    {
        for (int i = 0; i < handCardObjectList.Count; i++)
        {
            Card currentCard = handCardObjectList[i];
            CardTransform cardTransform = layoutManager.GetCardTransform(i, handCardObjectList.Count);

            //currentCard.transform.SetPositionAndRotation(cardTransform.pos, cardTransform.rotation);

            //���������ж�
            currentCard.UpdateCardState();
            

            currentCard.isAnimating = true;
            
            currentCard.transform.DOScale(Vector3.one, duration: 0.2f).SetDelay(delay).onComplete = () =>
            {
                currentCard.transform.DOMove(cardTransform.pos, duration: 0.5f).onComplete = () => currentCard.isAnimating = false;
                currentCard.transform.DORotateQuaternion(cardTransform.rotation, duration: 0.5f);
            };
            
            

            //���ÿ�������
            currentCard.GetComponent<SortingGroup>().sortingOrder = i;
            currentCard.UpdatePositionRotation(cardTransform.pos, cardTransform.rotation);
        }
    }


    /// <summary>
    /// ϴ��
    /// </summary>
    private void ShuffleDeck()
    {
        discardDeck.Clear();
        //����UI��ʾ����
        drawcountEvent.RaiseEvent(drawDeck.Count, this);
        discardCountEvent.RaiseEvent(discardDeck.Count, this);

        for(int i = 0; i < drawDeck.Count; i++)
        {
            CardDataSO temp = drawDeck[i];
            int randomIndex = Random.Range(i, drawDeck.Count);
            drawDeck[i] = drawDeck[randomIndex];
            drawDeck[randomIndex] = temp;
        }
    }

    /// <summary>
    /// �����߼����¼�����
    /// </summary>
    /// <param name="card"></param>
    public void DiscardCard(object obj)
    {
        Card card = obj as Card;
        discardDeck.Add(card.cardData);
        handCardObjectList.Remove(card);

        cardManager.DiscaedCard(card.gameObject);

        discardCountEvent.RaiseEvent(discardDeck.Count, this);

        SetCardLayout(delay: 0f);
    }

    /// <summary>
    /// �¼���������
    /// </summary>
    public void OnPlayerTurnEnd()
    {
        for(int i = 0; i < handCardObjectList.Count; i++)
        {
            discardDeck.Add(handCardObjectList[i].cardData);
            cardManager.DiscaedCard(handCardObjectList[i].gameObject);
        }

        handCardObjectList.Clear();
        discardCountEvent.RaiseEvent(discardDeck.Count, this);
    }

    public void ReleaseAllCards(object obj)
    {
        foreach (var card in handCardObjectList)
        {
            cardManager.DiscaedCard(card.gameObject);
        }

        handCardObjectList.Clear();
        InitializeDeck();
    }
    
    public void CopyRandomCard()
    {
        if (handCardObjectList.Count > 0)
        {
            int randomIndex = Random.Range(0, handCardObjectList.Count);
            Card selectedCard = handCardObjectList[randomIndex];
            CardDataSO cardData = selectedCard.cardData;
            
            // 创建复制的卡牌
            var cardObj = cardManager.GetCardObject().GetComponent<Card>();
            cardObj.Init(cardData);
            cardObj.transform.position = deckPosition;
            handCardObjectList.Add(cardObj);
            
            // 更新卡牌布局
            SetCardLayout(delay: 0f);
            Debug.Log($"复制了一张 {cardData.cardName} 卡牌");
        }
    }
    
    /// <summary>
    /// 更新所有手牌状态
    /// </summary>
    public void UpdateAllCardStates()
    {
        foreach (var card in handCardObjectList)
        {
            card.UpdateCardState();
        }
    }
}
