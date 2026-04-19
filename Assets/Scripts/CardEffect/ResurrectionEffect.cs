using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="ResurrectionEffect",menuName ="CardEffect/ResurrectionEffect")]

public class ResurrectionEffect : Effect
{
    public override void Execute(CharacterBase from, CharacterBase target)
    {
        if (targetType == EffectTargetType.self)
        {
            from.hasResurrection = true;
            Debug.Log("获得复活效果，被击倒后将以一半血量复活");
        }
    }
}
