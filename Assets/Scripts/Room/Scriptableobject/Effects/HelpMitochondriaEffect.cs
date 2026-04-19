using UnityEngine;

namespace EventSystem
{
    [CreateAssetMenu(fileName = "HelpMitochondriaEffect", menuName = "Event Effects/Help Mitochondria Effect")]
    public class HelpMitochondriaEffect : EventEffect
    {
        public override void Execute()
        {
            // 获得卡牌【有氧呼吸】
            CardManager cardManager = FindFirstObjectByType<CardManager>();
            CardDeck cardDeck = FindFirstObjectByType<CardDeck>();
            
            if (cardManager != null && cardDeck != null)
            {
                // 查找有氧呼吸卡牌
                CardDataSO aerobicRespirationCard = null;
                foreach (var cardData in cardManager.cardDataList)
                {
                    if (cardData.cardName == "有氧呼吸")
                    {
                        aerobicRespirationCard = cardData;
                        break;
                    }
                }
                
                if (aerobicRespirationCard != null)
                {
                    // 添加到卡组中
                    cardManager.UnlockCard(aerobicRespirationCard);
                    Debug.Log("Event: 获得卡牌【有氧呼吸】");
                }
            }
            
            // 失去1张"蛋白质"类卡牌，如果没有则扣除3点生命值
            bool hasProteinCard = false;
            if (cardDeck != null)
            {
                for (int i = cardDeck.handCardObjectList.Count - 1; i >= 0; i--)
                {
                    if (cardDeck.handCardObjectList[i].cardData.cardName == "蛋白质")
                    {
                        Card cardToRemove = cardDeck.handCardObjectList[i];
                        cardDeck.handCardObjectList.RemoveAt(i);
                        if (cardManager != null)
                        {
                            cardManager.DiscaedCard(cardToRemove.gameObject);
                        }
                        cardDeck.SetCardLayout(delay: 0f);
                        hasProteinCard = true;
                        Debug.Log("Event: 失去1张【蛋白质】卡牌");
                        break;
                    }
                }
            }
            
            if (!hasProteinCard)
            {
                Player player = FindFirstObjectByType<Player>();
                if (player != null)
                {
                    player.TakeDamage(3);
                    Debug.Log("Event: 扣除3点生命值");
                }
            }
        }
    }
}