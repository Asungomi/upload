using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="DamageMultiplierEffect",menuName ="CardEffect/DamageMultiplierEffect")]

public class DamageMultiplierEffect : Effect
{
    public int multiplier = 2;
    
    public override void Execute(CharacterBase from, CharacterBase target)
    {
        if (targetType == EffectTargetType.self)
        {
            if (from is Player player)
            {
                player.ActivateTurnDamageMultiplier(multiplier);
                player.ActivateAerobicRespirationEffect(1); // 设置有氧呼吸持续时间为1回合
                Debug.Log($"本回合内造成伤害*{multiplier}");
            }
        }
    }
}
