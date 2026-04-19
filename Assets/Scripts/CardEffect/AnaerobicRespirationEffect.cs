using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="AnaerobicRespirationEffect",menuName ="CardEffect/AnaerobicRespirationEffect")]

public class AnaerobicRespirationEffect : Effect
{
    public int damageMultiplier;
    public int damageTakenIncrease;
    public int duration;
    public override void Execute(CharacterBase from, CharacterBase target)
    {
        if (targetType == EffectTargetType.self)
        {
            if (from is Player player)
            {
                player.ActivateAnaerobicRespirationEffect(damageMultiplier, damageTakenIncrease, duration);
                Debug.Log($"激活无氧呼吸效果：下一次造成伤害*{damageMultiplier}，受到伤害+{damageTakenIncrease}，持续{duration}回合");
            }
        }
    }
}
