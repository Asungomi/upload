using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
[CreateAssetMenu(fileName ="HealEffect",menuName ="CardEffect/HealEffect")]

public class HealEffect : Effect
{
    public override void Execute(CharacterBase from, CharacterBase target)
    {
        if (targetType == EffectTargetType.self)
        {
            from.HealHealth(value);
        }
        if (targetType == EffectTargetType.Target)
        {
            target.HealHealth(value);
        }
    }

}
