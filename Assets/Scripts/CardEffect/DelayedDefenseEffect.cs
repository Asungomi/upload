using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="DelayedDefenseEffect",menuName ="CardEffect/DelayedDefenseEffect")]

public class DelayedDefenseEffect : Effect
{
    public int delayedDefense;
    public override void Execute(CharacterBase from, CharacterBase target)
    {
        if (targetType == EffectTargetType.self)
        {
            // 立即获得防御
            from.UpdateDefense(value);
            
            // 下回合获得防御
            if (from is Player player)
            {
                player.AddNextTurnDefense(delayedDefense);
            }
            
            Debug.Log($"立即获得{value}点防御，下回合获得{delayedDefense}点防御");
        }
    }
}
