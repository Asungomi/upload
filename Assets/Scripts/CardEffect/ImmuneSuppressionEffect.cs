using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName ="ImmuneSuppressionEffect",menuName ="CardEffect/ImmuneSuppressionEffect")]

public class ImmuneSuppressionEffect : Effect
{
    public override void Execute(CharacterBase from, CharacterBase target)
    {
        if (from is HIV hiv)
        {
            hiv.AddImmuneSuppression();
        }
    }
}
