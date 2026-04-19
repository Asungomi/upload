using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="EnergyCapIncreaseEffect",menuName ="CardEffect/EnergyCapIncreaseEffect")]

public class EnergyCapIncreaseEffect : Effect
{
    public override void Execute(CharacterBase from, CharacterBase target)
    {
        if (targetType == EffectTargetType.self)
        {
            if (from is Player player)
            {
                player.IncreaseEnergyCap(value);
                Debug.Log($"能量上限+{value}");
            }
        }
    }
}
