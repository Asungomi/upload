using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="MitochondriaEffect",menuName ="CardEffect/MitochondriaEffect")]

public class MitochondriaEffect : Effect
{
    public int energyIncrease;
    public int damageIncrease;
    public int duration;
    public override void Execute(CharacterBase from, CharacterBase target)
    {
        if (targetType == EffectTargetType.self)
        {
            if (from is Player player)
            {
                player.ActivateMitochondriaEffect(energyIncrease, damageIncrease, duration);
                Debug.Log($"激活线粒体效果：每回合初始能量+{energyIncrease}，造成伤害+{damageIncrease}，持续{duration}回合");
            }
        }
    }
}
