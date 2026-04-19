using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bacteriophage : Enemy
{
    // 最大生命值：40
    public int maxHealth = 40;
    public int replicationCount = 0;
    public bool hasMinion = false;
    public GameObject minionPrefab;
    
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
    
    public void AddReplication()
    {
        replicationCount++;
        if (replicationCount >= 3 && !hasMinion)
        {
            // 召唤小怪逻辑
            SummonMinion();
            replicationCount = 0;
        }
    }
    
    private void SummonMinion()
    {
        // 实现召唤小怪的逻辑
        if (minionPrefab != null)
        {
            // 实例化小怪，位置在噬菌体的右侧
            Vector3 spawnPosition = transform.position + new Vector3(3f, 0f, 0f);
            GameObject minion = Instantiate(minionPrefab, spawnPosition, Quaternion.identity);
            hasMinion = true;
            Debug.Log("噬菌体召唤了一个小怪");
        }
        else
        {
            Debug.LogError("Bacteriophage minionPrefab is not assigned!");
        }
    }
}