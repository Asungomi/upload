using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="PhospholipidEffect",menuName ="CardEffect/PhospholipidEffect")]

public class PhospholipidEffect : Effect
{
    public override void Execute(CharacterBase from, CharacterBase target)
    {
        if (targetType == EffectTargetType.self)
        {
            if (from.phospholipidCount != null)
            {
                from.phospholipidCount.SetValue(from.phospholipidCount.currentValue + value);
                Debug.Log($"获得{value}磷脂");
            }
        }
    }
}
