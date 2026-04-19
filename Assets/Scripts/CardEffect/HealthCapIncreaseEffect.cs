using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="HealthCapIncreaseEffect",menuName ="CardEffect/HealthCapIncreaseEffect")]

public class HealthCapIncreaseEffect : Effect
{
    public override void Execute(CharacterBase from, CharacterBase target)
    {
        if (targetType == EffectTargetType.self)
        {
            from.IncreaseHealthCap(value);
            Debug.Log($"生命上限+{value}");
        }
    }
}
