using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="SelfDamageEffect",menuName ="CardEffect/SelfDamageEffect")]

public class SelfDamageEffect : Effect
{
    public int selfDamage;
    public override void Execute(CharacterBase from, CharacterBase target)
    {
        // 对敌人造成伤害
        if (target != null)
        {
            var damage = (int)Mathf.Round(value * from.baseStrength);
            target.TakeDamage(damage);
        }
        
        // 对自己造成伤害
        from.TakeDamage(selfDamage);
        Debug.Log($"对敌人造成{value}点伤害，对自己造成{selfDamage}点伤害");
    }
}
