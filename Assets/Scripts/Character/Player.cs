using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : CharacterBase
{
    public IntVariable playerMana;
    public int maxMana;
    public int CurrentMana { get => playerMana.currentValue; set => playerMana.SetValue(value); }
    
    [Header("Events")]
    public ObjectEventSO playerTurnBeginEvent;
    public ObjectEventSO playerTurnEndEvent;
    
    // 线粒体效果
    public int mitochondriaEnergyIncrease;
    public int mitochondriaDamageIncrease;
    public int mitochondriaDuration;
    
    // 伤害加成效果
    public int damageBuff;
    
    // 无氧呼吸效果
    public int anaerobicDamageMultiplier;
    public int anaerobicDamageTakenIncrease;
    public int anaerobicDuration;
    public bool anaerobicUsed;
    
    // 能量消耗减少效果
    public int energyCostReduction;
    
    // 防御回复效果
    public int regenDefenseAmount;
    public int regenDefenseDuration;
    
    // 有氧呼吸效果
    public int aerobicDuration;
    
    // 本回合伤害倍数效果
    public int turnDamageMultiplier = 1;
    
    // 易伤效果
    public int vulnerabilityDuration;
    public float vulnerabilityMultiplier = 1.5f;
    
    // 中毒效果
    public int poisonStacks;
    
    // 回合计数器
    public int turnCounter = 0;
    
    // 核糖体效果
    public bool hasRibosomeEffect;
    public int ribosomeTurns;
    
    // 高尔基体效果
    public bool hasGolgiEffect;
    
    // 内质网效果
    public bool hasEndoplasmicReticulumEffect;
    
    // 延迟效果列表
    public List<DelayedEffect> delayedEffects = new List<DelayedEffect>();
    
    // 延迟效果类
    public class DelayedEffect
    {
        public int targetTurn;
        public int defenseAmount;
        
        public DelayedEffect(int targetTurn, int defenseAmount)
        {
            this.targetTurn = targetTurn;
            this.defenseAmount = defenseAmount;
        }
    }
    
    private void OnEnable()
    {
        Debug.Log($"Player OnEnable: maxMana={maxMana}, playerMana={playerMana}, playerMana?.currentValue={playerMana?.currentValue}");
        if (playerMana != null)
        {
            playerMana.maxValue = maxMana;
            CurrentMana = playerMana.maxValue;//设置初始能量值
            Debug.Log($"Player OnEnable: CurrentMana set to {CurrentMana}");
        }
        else
        {
            Debug.LogError("Player OnEnable: playerMana is null!");
        }
        if (playerTurnBeginEvent != null)
        {
            // 先移除再添加，避免重复订阅
            playerTurnBeginEvent.OnEventRaised -= OnPlayerTurnBegin;
            playerTurnBeginEvent.OnEventRaised += OnPlayerTurnBegin;
            Debug.Log("Player subscribed to playerTurnBeginEvent");
        }
        if (playerTurnEndEvent != null)
        {
            // 先移除再添加，避免重复订阅
            playerTurnEndEvent.OnEventRaised -= OnPlayerTurnEnd;
            playerTurnEndEvent.OnEventRaised += OnPlayerTurnEnd;
            Debug.Log("Player subscribed to playerTurnEndEvent");
        }
    }
    
    private void OnDisable()
    {
        if (playerTurnBeginEvent != null)
        {
            playerTurnBeginEvent.OnEventRaised -= OnPlayerTurnBegin;
            Debug.Log("Player unsubscribed from playerTurnBeginEvent");
        }
        if (playerTurnEndEvent != null)
        {
            playerTurnEndEvent.OnEventRaised -= OnPlayerTurnEnd;
            Debug.Log("Player unsubscribed from playerTurnEndEvent");
        }
    }

    public void NewTurn()
    {
        // 增加回合计数器
        turnCounter++;
        Debug.Log($"第{turnCounter}回合开始，调用堆栈: {System.Environment.StackTrace}");
        
        CurrentMana = maxMana;
        
        // 应用防御回复效果
        UpdateRegenDefense();
        
        // 检查并触发延迟效果
        CheckDelayedEffects();
        
        // 应用线粒体效果
        if (mitochondriaDuration > 0)
        {
            CurrentMana += mitochondriaEnergyIncrease;
            mitochondriaDuration--;
            Debug.Log($"线粒体效果生效：能量+{mitochondriaEnergyIncrease}，伤害加成+{mitochondriaDamageIncrease}，剩余{mitochondriaDuration+1}回合");
            
            if (mitochondriaDuration <= 0)
            {
                mitochondriaEnergyIncrease = 0;
                mitochondriaDamageIncrease = 0;
                Debug.Log("线粒体效果结束");
            }
        }
        
        // 更新无氧呼吸效果持续时间
        if (anaerobicDuration > 0)
        {
            anaerobicDuration--;
            if (anaerobicDuration <= 0)
            {
                anaerobicDamageMultiplier = 1;
                anaerobicDamageTakenIncrease = 0;
                anaerobicUsed = false;
                Debug.Log("无氧呼吸效果结束");
            }
        }
        
        // 更新易伤效果持续时间
        if (vulnerabilityDuration > 0)
        {
            vulnerabilityDuration--;
            if (vulnerabilityDuration <= 0)
            {
                Debug.Log("易伤效果结束");
            }
        }
        
        // 应用中毒效果
        if (poisonStacks > 0)
        {
            TakeDamage(poisonStacks);
            poisonStacks--;
            Debug.Log($"中毒效果造成{poisonStacks + 1}点伤害，剩余{poisonStacks}层");
        }
        
        // 更新核糖体效果
        if (hasRibosomeEffect && ribosomeTurns > 0)
        {
            ribosomeTurns--;
            if (ribosomeTurns <= 0)
            {
                hasRibosomeEffect = false;
                ribosomeTurns = 0;
                Debug.Log("核糖体效果结束");
            }
        }
        
        // 更新所有手牌状态
        UpdateAllCardStates();
    }
    
    // 更新所有手牌状态
    private void UpdateAllCardStates()
    {
        CardDeck cardDeck = FindFirstObjectByType<CardDeck>();
        if (cardDeck != null)
        {
            cardDeck.UpdateAllCardStates();
            Debug.Log("更新了所有手牌状态");
        }
    }
    
    // 检查并触发延迟效果
    private void CheckDelayedEffects()
    {
        List<DelayedEffect> effectsToRemove = new List<DelayedEffect>();
        
        foreach (var effect in delayedEffects)
        {
            if (effect.targetTurn == turnCounter)
            {
                UpdateDefense(effect.defenseAmount);
                Debug.Log($"获得{effect.defenseAmount}点防御");
                effectsToRemove.Add(effect);
            }
        }
        
        // 移除已触发的效果
        foreach (var effect in effectsToRemove)
        {
            delayedEffects.Remove(effect);
        }
        
        // 检查是否还有针对下回合的延迟防御效果
        bool hasNextTurnDefense = false;
        foreach (var effect in delayedEffects)
        {
            if (effect.targetTurn == turnCounter + 1)
            {
                hasNextTurnDefense = true;
                break;
            }
        }
        
        // 如果没有针对下回合的延迟防御效果，重置高尔基体和内质网的效果标志
        if (!hasNextTurnDefense)
        {
            hasGolgiEffect = false;
            hasEndoplasmicReticulumEffect = false;
        }
        
        // 如果没有延迟效果，重置所有效果标志
        if (delayedEffects.Count == 0)
        {
            hasRibosomeEffect = false;
            ribosomeTurns = 0;
        }
    }
    
    public void OnPlayerTurnBegin(object data)
    {
        NewTurn();
    }
    
    public void OnPlayerTurnEnd(object data)
    {
        // 重置伤害加成效果
        damageBuff = 0;
        
        // 重置能量消耗减少效果
        energyCostReduction = 0;
        
        // 重置本回合伤害倍数效果
        turnDamageMultiplier = 1;
        
        // 重置有氧呼吸效果
        aerobicDuration = 0;
    }
    
    public void UpdateMana(int cost)
    {
        // 应用能量消耗减少效果
        int modifiedCost = cost - energyCostReduction;
        if (modifiedCost < 0)
            modifiedCost = 0;
        
        CurrentMana -= modifiedCost;
        if (CurrentMana <= 0)
            CurrentMana = 0;
    }
    
    public void IncreaseEnergyCap(int amount)
    {
        maxMana += amount;
        playerMana.maxValue = maxMana;
        Debug.Log($"能量上限增加到 {maxMana}");
    }
    
    public void ActivateMitochondriaEffect(int energyIncrease, int damageIncrease, int duration)
    {
        mitochondriaEnergyIncrease = energyIncrease;
        mitochondriaDamageIncrease = damageIncrease;
        mitochondriaDuration = duration;
    }
    
    public void ActivateDamageBuff(int value)
    {
        damageBuff = value;
    }
    
    public void AddNextTurnDefense(int value)
    {
        // 计算目标回合（下一回合）
        int targetTurn = turnCounter + 1;
        delayedEffects.Add(new DelayedEffect(targetTurn, value));
        Debug.Log($"将在第{targetTurn}回合获得{value}点防御");
    }
    
    public void AddNextNextTurnDefense(int value)
    {
        // 计算目标回合（下下回合）
        int targetTurn = turnCounter + 2;
        delayedEffects.Add(new DelayedEffect(targetTurn, value));
        hasRibosomeEffect = true;
        ribosomeTurns = 2;
        Debug.Log($"将在第{targetTurn}回合获得{value}点防御");
    }
    
    public void ActivateAnaerobicRespirationEffect(int damageMultiplier, int damageTakenIncrease, int duration)
    {
        anaerobicDamageMultiplier = damageMultiplier;
        anaerobicDamageTakenIncrease = damageTakenIncrease;
        anaerobicDuration = duration;
        anaerobicUsed = false;
    }
    
    public void ActivateEnergyCostReduction(int value)
    {
        energyCostReduction = value;
    }
    
    public int GetEnergyCostReduction()
    {
        return energyCostReduction;
    }
    
    public void ActivateRegenDefenseEffect(int amount, int duration)
    {
        regenDefenseAmount = amount;
        regenDefenseDuration = duration;
    }
    
    public void ActivateAerobicRespirationEffect(int duration)
    {
        aerobicDuration = duration;
    }
    
    public void ActivateTurnDamageMultiplier(int multiplier)
    {
        turnDamageMultiplier = multiplier;
    }
    
    public void UpdateRegenDefense()
    {
        if (regenDefenseDuration > 0)
        {
            UpdateDefense(regenDefenseAmount);
            regenDefenseDuration--;
            Debug.Log($"回复{regenDefenseAmount}点防御，剩余{regenDefenseDuration}回合");
            
            if (regenDefenseDuration <= 0)
            {
                regenDefenseAmount = 0;
                Debug.Log("防御回复效果结束");
            }
        }
    }
    
    public int GetDamageIncrease()
    {
        return mitochondriaDamageIncrease + damageBuff;
    }

    public void NewGame()
    {
        CurrentHP = MaxHp;
        isDead = false;
        buffRound.currentValue = buffRound.maxValue;
        ResetDefense();
        
        // 重置回合计数器
        turnCounter = 0;
        
        // 清空延迟效果列表
        delayedEffects.Clear();
        
        // 重置线粒体效果
        mitochondriaEnergyIncrease = 0;
        mitochondriaDamageIncrease = 0;
        mitochondriaDuration = 0;
        
        // 重置伤害加成效果
        damageBuff = 0;
        
        // 重置无氧呼吸效果
        anaerobicDamageMultiplier = 1;
        anaerobicDamageTakenIncrease = 0;
        anaerobicDuration = 0;
        anaerobicUsed = false;
        
        // 重置能量消耗减少效果
        energyCostReduction = 0;
        
        // 重置防御回复效果
        regenDefenseAmount = 0;
        regenDefenseDuration = 0;
        
        // 重置有氧呼吸效果
        aerobicDuration = 0;
        
        // 重置易伤效果
        vulnerabilityDuration = 0;
        
        // 重置中毒效果
        poisonStacks = 0;
        
        // 重置核糖体效果
                hasRibosomeEffect = false;
                ribosomeTurns = 0;
                
                // 重置高尔基体效果
                hasGolgiEffect = false;
                
                // 重置内质网效果
                hasEndoplasmicReticulumEffect = false;
    }
    
    public override void TakeDamage(int damage)
    {
        // 应用无氧呼吸效果的伤害增加
        int modifiedDamage = damage;
        if (anaerobicDamageTakenIncrease > 0)
        {
            modifiedDamage += anaerobicDamageTakenIncrease;
        }
        // 应用易伤效果
        if (vulnerabilityDuration > 0)
        {
            Debug.Log($"易伤效果生效，当前vulnerabilityDuration={vulnerabilityDuration}，伤害从{modifiedDamage}增加到{Mathf.RoundToInt(modifiedDamage * vulnerabilityMultiplier)}");
            modifiedDamage = Mathf.RoundToInt(modifiedDamage * vulnerabilityMultiplier);
        }
        else
        {
            Debug.Log($"易伤效果未生效，当前vulnerabilityDuration={vulnerabilityDuration}");
        }
        base.TakeDamage(modifiedDamage);
    }
    
    public int GetDamageMultiplier()
    {
        int multiplier = 1;
        
        // 应用本回合伤害倍数效果
        if (turnDamageMultiplier > 1)
        {
            multiplier *= turnDamageMultiplier;
        }
        
        // 应用无氧呼吸效果的伤害倍增
        if (!anaerobicUsed && anaerobicDamageMultiplier > 1)
        {
            anaerobicUsed = true;
            multiplier *= anaerobicDamageMultiplier;
        }
        
        return multiplier;
    }
    
    public void UpdateAnaerobicDuration()
    {
        if (anaerobicDuration > 0)
        {
            anaerobicDuration--;
            if (anaerobicDuration <= 0)
            {
                anaerobicDamageMultiplier = 1;
                anaerobicDamageTakenIncrease = 0;
                anaerobicUsed = false;
                Debug.Log("无氧呼吸效果结束");
            }
        }
    }
    
    public void ActivateVulnerabilityEffect(int duration)
    {
        vulnerabilityDuration = duration;
        Debug.Log($"易伤效果激活，持续{duration}回合，当前vulnerabilityDuration={vulnerabilityDuration}");
    }
    
    public void ActivatePoisonEffect(int stacks)
    {
        poisonStacks += stacks;
        Debug.Log($"中毒效果激活，增加{stacks}层，当前{poisonStacks}层");
    }
    
    // 激活高尔基体效果
    public void ActivateGolgiEffect()
    {
        hasGolgiEffect = true;
        Debug.Log("高尔基体效果激活");
    }
    
    // 激活内质网效果
    public void ActivateEndoplasmicReticulumEffect()
    {
        hasEndoplasmicReticulumEffect = true;
        Debug.Log("内质网效果激活");
    }
}
