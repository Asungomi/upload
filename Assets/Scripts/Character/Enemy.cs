using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : CharacterBase
{
    public EnemyActionDataSO actionDataSO;
    public EnemyAction currentAction;

    protected Player player;
    

    public virtual void OnPlayerTurnBegin()
    {
        var radomIndex = Random.Range(minInclusive: 0, actionDataSO.actions.Count);
        currentAction = actionDataSO.actions[radomIndex];
        player = GameObject.FindGameObjectWithTag(tag: "Player").GetComponent<Player>();
    }
    public virtual void OnenemyTurnBegin()
    {
        ResetDefense();
        switch (currentAction.effect.targetType)
        {
            case EffectTargetType.self:
                Skill();
                break;
            case EffectTargetType.Target:
                Attack();
                break;
            case EffectTargetType.ALL:
                break;
        }
    }
    public virtual void Skill()
    {
        StartCoroutine(ProcessDelayAction(actionName: "skill"));
    }
    public virtual void Attack()
    {
        StartCoroutine(ProcessDelayAction(actionName: "attack"));
    }

    IEnumerator ProcessDelayAction(string actionName)
    {
        animator.SetTrigger(actionName);
        yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(layerIndex: 0).normalizedTime % 1.0f > 0.6f
                                        && !animator.IsInTransition(0)
                                        && animator.GetCurrentAnimatorStateInfo(0).IsName(actionName));
        if (actionName == "attack")
            currentAction.effect.Execute(this, player);
        else
            currentAction.effect.Execute(this, this);
    }
}
