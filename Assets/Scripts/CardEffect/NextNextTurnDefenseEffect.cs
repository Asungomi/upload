using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="NextNextTurnDefenseEffect",menuName ="CardEffect/NextNextTurnDefenseEffect")]

public class NextNextTurnDefenseEffect : Effect
{
    public override void Execute(CharacterBase from, CharacterBase target)
    {
        if (targetType == EffectTargetType.self)
        {
            if (from is Player player)
            {
                player.AddNextNextTurnDefense(value);
                Debug.Log($"将在下下回合获得{value}点防御");
            }
        }
    }
}