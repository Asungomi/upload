using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class GameplayPanel : MonoBehaviour
{
    [Header(header: "事件广播")]
    public ObjectEventSO playerTurnEndEvent;

    private VisualElement rootElement;
    private Label energyAmountLabel, drawAmountLabel, discardAmountLabel, turnLabel;
    private Button endTurnButton;
    private Player player;

    private void OnEnable()
    {
        rootElement = GetComponent<UIDocument>().rootVisualElement;

        //初始化各种UI元素和事件监听事件
        energyAmountLabel = rootElement.Q<Label>(name: "EnergyAmount");
        drawAmountLabel = rootElement.Q<Label>(name: "DrawAmount");
        discardAmountLabel = rootElement.Q<Label>(name: "DiscardAmount");
        turnLabel = rootElement.Q<Label>(name: "TurnLabel");
        endTurnButton = rootElement.Q<Button>(name: "EndTurn");

        if (endTurnButton != null)
        {
            endTurnButton.clicked += OnEndTurnButtonClicked;
        }

        // 初始化player引用
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.GetComponent<Player>();
        }

        if (drawAmountLabel != null)
        {
            drawAmountLabel.text = "0";
        }
        if (discardAmountLabel != null)
        {
            discardAmountLabel.text = "0";
        }
        if (energyAmountLabel != null)
        {
            energyAmountLabel.text = "0";
        }
        if (turnLabel != null)
        {
            turnLabel.text = "游戏开始";
        }
    }

    private void OnEndTurnButtonClicked()
    {
        if (playerTurnEndEvent != null)
        {
            playerTurnEndEvent.RaiseEvent(null, this);
        }
    }

    public void UpdateDrawDeckAmount(int amount)
    {
        if (drawAmountLabel != null)
        {
            drawAmountLabel.text = amount.ToString();
        }
    }

    public void UpdateDiscardDeckAmount(int amount)
    {
        if (discardAmountLabel != null)
        {
            discardAmountLabel.text = amount.ToString();
        }
    }

    public void UpdateEnergyAmount(int amount)
    {
        if (energyAmountLabel != null)
        {
            energyAmountLabel.text = amount.ToString();
        }
    }

    public void OnEnemyTurnBegin()
    {
        if (endTurnButton != null)
        {
            endTurnButton.SetEnabled(value: false);
        }
        if (turnLabel != null)
        {
            turnLabel.text = "敌人回合";
            turnLabel.style.color = new StyleColor(Color.white);
        }
    }
    public void OnPlayerTurnBegin()
    {
        if (endTurnButton != null)
        {
            endTurnButton.SetEnabled(value: true);
        }
        if (turnLabel != null)
        {
            turnLabel.text = "玩家回合";
            turnLabel.style.color = new StyleColor(Color.white);
        }
    }

    private void Update()
    {
        if (player != null && energyAmountLabel != null)
        {
            // 更新能量显示，考虑能量消耗减少效果
            int currentEnergy = player.CurrentMana;
            int energyReduction = player.GetEnergyCostReduction();
            if (energyReduction > 0)
            {
                energyAmountLabel.text = $"{currentEnergy} (-{energyReduction})";
            }
            else
            {
                energyAmountLabel.text = currentEnergy.ToString();
            }
            Debug.Log($"GameplayPanel Update: CurrentMana={currentEnergy}, energyReduction={energyReduction}, energyAmountLabel.text={energyAmountLabel.text}");
        }
    }
}