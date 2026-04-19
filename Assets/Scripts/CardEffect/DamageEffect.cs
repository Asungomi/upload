using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName ="DamageEffect",menuName ="CardEffect/DamageEffect")]

public class DamageEffect : Effect
{
    public override void Execute(CharacterBase from, CharacterBase target)
    {
        if (targetType == EffectTargetType.Target)
        {
            // 计算伤害加成和倍增
            int damage = value;
            if (from is Player player)
            {
                damage += player.GetDamageIncrease();
                int multiplier = player.GetDamageMultiplier();
                damage *= multiplier;
                Debug.Log($"伤害计算：基础伤害{value} + 伤害加成{player.GetDamageIncrease()} = {value + player.GetDamageIncrease()} * 伤害倍数{multiplier} = 总伤害{damage}");
            }

            if (target is Player playerTarget)
            {
                playerTarget.TakeDamage(damage);
            }
            else
            {
                target.TakeDamage(damage);
            }
        }
    }

}