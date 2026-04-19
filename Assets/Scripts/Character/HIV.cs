using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HIV : Boss
{
    // 最大生命值：65
    public int maxHealth = 65;
    public int immuneSuppressionCount = 0;
    private const int IMMUNE_SUPPRESSION_THRESHOLD = 5;
    private const int IMMUNE_SUPPRESSION_DAMAGE = 25;
    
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
    
    public void AddImmuneSuppression()
    {
        immuneSuppressionCount++;
        if (immuneSuppressionCount >= IMMUNE_SUPPRESSION_THRESHOLD)
        {
            // 对玩家造成25点伤害
            DealMassiveDamage();
            immuneSuppressionCount = 0;
        }
    }
    
    private void DealMassiveDamage()
    {
        // 实现对玩家造成大量伤害的逻辑
        Player player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
        if (player != null)
        {
            player.TakeDamage(IMMUNE_SUPPRESSION_DAMAGE);
            Debug.Log("HIV达到免疫抑制阈值，对玩家造成25点伤害");
        }
        else
        {
            Debug.LogError("Player not found!");
        }
    }
    
    public void ApplyVulnerability(Player player)
    {
        // 为玩家添加易伤效果
        // 实际实现需要根据项目的状态系统进行调整
        Debug.Log("HIV对玩家添加了易伤效果");
    }
    
    public void HealSelf(int amount)
    {
        // 自我治疗逻辑
        CurrentHP += amount;
        CurrentHP = Mathf.Min(CurrentHP, MaxHp);
        Debug.Log($"HIV恢复了{amount}点生命值");
    }
    
    public void GainDefense(int amount)
    {
        // 获得防御逻辑
        UpdateDefense(amount);
        Debug.Log($"HIV获得了{amount}点防御");
    }
}