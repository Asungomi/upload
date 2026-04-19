using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName ="PoisonEffect",menuName ="CardEffect/PoisonEffect")]

public class PoisonEffect : Effect
{
    public override void Execute(CharacterBase from, CharacterBase target)
    {
        if (target is Player player)
        {
            player.ActivatePoisonEffect(value);
        }
    }
}
