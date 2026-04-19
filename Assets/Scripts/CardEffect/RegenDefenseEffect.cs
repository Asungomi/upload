using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="RegenDefenseEffect",menuName ="CardEffect/RegenDefenseEffect")]

public class RegenDefenseEffect : Effect
{
    public int duration;
    public override void Execute(CharacterBase from, CharacterBase target)
    {
        if (targetType == EffectTargetType.self)
        {
            if (from is Player player)
            {
                player.ActivateRegenDefenseEffect(value, duration);
                Debug.Log($"每回合回复{value}点防御，持续{duration}回合");
            }
        }
    }
}
