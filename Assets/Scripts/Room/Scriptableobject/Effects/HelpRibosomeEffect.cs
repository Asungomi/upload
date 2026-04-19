using UnityEngine;

namespace EventSystem
{
    [CreateAssetMenu(fileName = "HelpRibosomeEffect", menuName = "Event Effects/Help Ribosome Effect")]
    public class HelpRibosomeEffect : EventEffect
    {
        public override void Execute()
        {
            // 获得卡牌【蛋白质】
            CardManager cardManager = FindFirstObjectByType<CardManager>();
            CardDeck cardDeck = FindFirstObjectByType<CardDeck>();
            
            if (cardManager != null && cardDeck != null)
            {
                // 查找蛋白质卡牌
                CardDataSO proteinCard = null;
                foreach (var cardData in cardManager.cardDataList)
                {
                    if (cardData.cardName == "蛋白质")
                    {
                        proteinCard = cardData;
                        break;
                    }
                }
                
                if (proteinCard != null)
                {
                    // 添加到卡组中
                    cardManager.UnlockCard(proteinCard);
                    Debug.Log("Event: 获得卡牌【蛋白质】");
                }
            }
            
            // 接下来2回合，每回合初始能量减少1点
            Player player = FindFirstObjectByType<Player>();
            if (player != null)
            {
                // 这里需要在Player类中添加一个方法来处理能量减少效果
                // 暂时只打印日志
                Debug.Log("Event: 接下来2回合，每回合初始能量减少1点");
            }
        }
    }
}