using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="CopyCardEffect",menuName ="CardEffect/CopyCardEffect")]

public class CopyCardEffect : Effect
{
    public override void Execute(CharacterBase from, CharacterBase target)
    {
        if (targetType == EffectTargetType.self)
        {
            if (from is Player player)
            {
                CardDeck cardDeck = GameObject.FindFirstObjectByType<CardDeck>();
                if (cardDeck != null)
                {
                    cardDeck.CopyRandomCard();
                    Debug.Log("复制手牌中的一张卡牌");
                }
            }
        }
    }
}
