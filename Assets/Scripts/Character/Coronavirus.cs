using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coronavirus : Enemy
{
    // 最大生命值：60
    public int maxHealth = 60;
    
    protected override void Start()
    {
        base.maxHp = maxHealth;
        base.Start();
    }
    
    public override void OnPlayerTurnBegin()
    {
        base.OnPlayerTurnBegin();
    }
    
    public override void OnenemyTurnBegin()
    {
        base.OnenemyTurnBegin();
    }
    
    public override void Skill()
    {
        base.Skill();
    }
    
    public override void Attack()
    {
        base.Attack();
    }
}