using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EColi : Enemy
{
    // 最大生命值：70
    public int maxHealth = 70;
    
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
        // 技能逻辑将通过EnemyActionDataSO配置
    }
    
    public override void Attack()
    {
        base.Attack();
    }
    
    public void ApplyPoison(Player player, int stacks)
    {
        // 为玩家添加中毒效果
        // 实际实现需要根据项目的状态系统进行调整
        Debug.Log($"大肠杆菌对玩家添加了{stacks}层中毒");
    }
    
    public void HealSelf(int amount)
    {
        // 自我治疗逻辑
        CurrentHP += amount;
        CurrentHP = Mathf.Min(CurrentHP, MaxHp);
        Debug.Log($"大肠杆菌恢复了{amount}点生命值");
    }
}