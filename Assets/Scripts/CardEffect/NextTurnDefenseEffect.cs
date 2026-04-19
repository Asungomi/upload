using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NextTurnDefenseEffect",menuName = "CardEffect/NextTurnDefenseEffect")]

public class NextTurnDefenseEffect : Effect
{
    public int delayTurns = 1; // 默认为1，即下一回合
    
    public override void Execute(CharacterBase from, CharacterBase target)
    {
        if (targetType == EffectTargetType.self)
        {
            if (from is Player player)
            {
                if (delayTurns == 1)
                {
                    player.AddNextTurnDefense(value);
                    Debug.Log($"下回合获得{value}点防御");
                }
                else if (delayTurns == 2)
                {
                    player.AddNextNextTurnDefense(value);
                    Debug.Log($"下下回合获得{value}点防御");
                }
            }
        }
        if (targetType == EffectTargetType.Target)
        {
            if (target is Player playerTarget)
            {
                if (delayTurns == 1)
                {
                    playerTarget.AddNextTurnDefense(value);
                    Debug.Log($"目标下回合获得{value}点防御");
                }
                else if (delayTurns == 2)
                {
                    playerTarget.AddNextNextTurnDefense(value);
                    Debug.Log($"目标下下回合获得{value}点防御");
                }
            }
        }
    }
}
