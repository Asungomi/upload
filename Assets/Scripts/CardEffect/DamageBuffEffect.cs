using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="DamageBuffEffect",menuName ="CardEffect/DamageBuffEffect")]

public class DamageBuffEffect : Effect
{
    public override void Execute(CharacterBase from, CharacterBase target)
    {
        if (targetType == EffectTargetType.self)
        {
            if (from is Player player)
            {
                player.ActivateDamageBuff(value);
                Debug.Log($"激活伤害加成效果：本回合内造成伤害+{value}");
            }
        }
    }
}
