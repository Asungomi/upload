using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterBase : MonoBehaviour
{
    public int maxHp;
    public IntVariable hp;
    public IntVariable defense;
    public IntVariable buffRound;
    public IntVariable phospholipidCount;

    public int CurrentHP { get => hp.currentValue; set => hp.SetValue(value); }
    public int MaxHp { get => hp.maxValue; }
    public int PhospholipidCount { get => phospholipidCount.currentValue; set => phospholipidCount.SetValue(value); }
    protected Animator animator;

    public bool isDead;
    public bool hasResurrection;
    public bool hasShield;
    public GameObject buff;
    public GameObject debuff;

    //力量相关
    public float baseStrength = 1f;
    private float strengthEffect = 0.5f;
    [Header("广播")]
    public ObjectEventSO characterDeadEvent;

    protected virtual void Awake()
    {
        animator = GetComponentInChildren<Animator>();
    }

    protected virtual void Start()
    {
        hp.maxValue = maxHp;
        CurrentHP = MaxHp;
        buffRound.currentValue = buffRound.maxValue;
        if (phospholipidCount != null)
        {
            phospholipidCount.SetValue(0);
        }
        hasResurrection = false;
        hasShield = false;
    }

    protected virtual void Update()
    {
        animator.SetBool(name: "isDead", isDead);
    }

    public virtual void TakeDamage(int damage)
    {
        // 检查是否有护盾
        if (hasShield)
        {
            hasShield = false;
            Debug.Log("护盾抵消了一次伤害");
            return;
        }
        
        // 检查是否有磷脂可以抵消伤害
        if (phospholipidCount != null && phospholipidCount.currentValue >= 2)
        {
            phospholipidCount.SetValue(phospholipidCount.currentValue - 2);
            Debug.Log("使用2个磷脂抵消了一次伤害");
            return;
        }
        
        var currentDamage = (damage - defense.currentValue) >= 0 ? (damage - defense.currentValue) : 0;
        var currentDefense = (damage - defense.currentValue) >= 0 ? 0 : (defense.currentValue - damage);
        if (CurrentHP > currentDamage)
        {
            CurrentHP -= currentDamage;
            defense.SetValue(currentDefense);
            // 播放受伤动画
            animator.SetTrigger("hit");
            //Debug.Log("currentHP:" + CurrentHP);
        }
        else
        {
            // 检查是否有复活效果
            if (hasResurrection)
            {
                CurrentHP = MaxHp / 2;
                defense.SetValue(0);
                hasResurrection = false;
                Debug.Log("触发复活效果，以一半血量复活");
                return;
            }
            
            CurrentHP = 0;
            defense.SetValue(0);
            //当前角色死亡
            isDead = true;
            characterDeadEvent.RaiseEvent(this, this);
        }
    }

    public void UpdateDefense(int amount)
    {
        var value = defense.currentValue + amount;
        defense.SetValue(value);
    }

    public void ResetDefense()
    {
        defense.SetValue(value: 0);
    }

    public void ActivateShield()
    {
        hasShield = true;
    }

    public void HealHealth(int amount)
    {
        CurrentHP += amount;
        CurrentHP = Mathf.Min(CurrentHP, MaxHp);
        buff.SetActive(value: true);
    }
    
    public void IncreaseHealthCap(int amount)
    {
        maxHp += amount;
        hp.maxValue = maxHp;
        CurrentHP = MaxHp;
        Debug.Log($"生命上限增加到 {maxHp}");
    }

    public void SetupStrength(int round,bool isPositive)
    {
        if (isPositive)
        {
            float newStrength = baseStrength + strengthEffect;
            baseStrength = Mathf.Min(newStrength, b: 1.5f);
            buff.SetActive(true);
        }
        else
        {
            debuff.SetActive(true);
            baseStrength = 1 - strengthEffect;
        }

        var currentRound = buffRound.currentValue + round;

        if (baseStrength == 1)
            buffRound.SetValue(value: 0);
        else
            buffRound.SetValue(currentRound);
    }

    /// <summary>
    /// 回合转换事件监听
    /// </summary>
    public void UpdateStrengthRound()
    {
        buffRound.SetValue(buffRound.currentValue - 1);
        if (buffRound.currentValue <= 0)
        {
            buffRound.SetValue(value: 0);
            baseStrength = 1;
        }
    }
}
