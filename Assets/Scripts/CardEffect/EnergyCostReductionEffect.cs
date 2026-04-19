using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="EnergyCostReductionEffect",menuName ="CardEffect/EnergyCostReductionEffect")]

public class EnergyCostReductionEffect : Effect
{
    public override void Execute(CharacterBase from, CharacterBase target)
    {
        if (targetType == EffectTargetType.self)
        {
            if (from is Player player)
            {
                player.ActivateEnergyCostReduction(value);
                Debug.Log($"本回合内消耗的能量-{value}");
            }
        }
    }
}
