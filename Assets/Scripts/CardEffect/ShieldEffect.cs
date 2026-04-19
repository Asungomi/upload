using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="ShieldEffect",menuName ="CardEffect/ShieldEffect")]

public class ShieldEffect : Effect
{
    public override void Execute(CharacterBase from, CharacterBase target)
    {
        if (targetType == EffectTargetType.self)
        {
            from.ActivateShield();
            Debug.Log("获得一个护盾，可抵御下一次受到的伤害");
        }
    }
}
