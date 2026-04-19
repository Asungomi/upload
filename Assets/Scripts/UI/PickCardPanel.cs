using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.VFX;

public class PickCardPanel : MonoBehaviour
{
    public CardManager cardManager;
    private VisualElement rootElenmet;
    public VisualTreeAsset cardTemplate;
    private VisualElement cardContainer;
    private CardDataSO currentCardData;

    private Button confirmButton;

    [Header("广播事件")]
    public ObjectEventSO finishPickCardEvent;

    private List<Button> cardButtons = new();

    private void OnEnable()
    {
        rootElenmet = GetComponent<UIDocument>().rootVisualElement;
        cardContainer = rootElenmet.Q<VisualElement>(name:"Container");
        confirmButton = rootElenmet.Q<Button>("ConfirmButton");

        confirmButton.clicked += OnConfirmButtonClicked;

        for(int i = 0; i < 3; i++)
        {
            var card = cardTemplate.Instantiate();
            var data = cardManager.GetNewCardData();
            //初始化
            InitCard(card, data);
            var cardButton = card.Q<Button>("Card");
            cardContainer.Add(card);
            cardButtons.Add(cardButton);

            cardButton.clicked += () => OnCardClicked(cardButton,data);
        }
    }

    private void OnConfirmButtonClicked()
    {
        cardManager.UnlockCard(currentCardData);
        finishPickCardEvent.RaiseEvent(null, this);
    }

    private void OnCardClicked(Button cardButton,CardDataSO data)
    {
        currentCardData = data;

        //Debug.Log("Card clicked:" + currentCardData.cardName);
        for(int i = 0; i < cardButtons.Count; i++)
        {
            if (cardButtons[i] == cardButton)
                cardButtons[i].SetEnabled(false);
            else
                cardButtons[i].SetEnabled(true);
        }
    }

    public void InitCard(VisualElement card,CardDataSO cardData)
    {
        

        var cardSpriteElement = card.Q<VisualElement>("CardSprite");
        var cardCost = card.Q<Label>("EnergyCost");
        var cardType=card.Q<Label>("CardType");
        var cardDescription = card.Q<Label>("CardDescription");
        var cardName = card.Q<Label>("CardName");

        cardSpriteElement.style.backgroundImage = new StyleBackground(cardData.cardImage);
        cardName.text = cardData.cardName;
        cardCost.text = cardData.cost.ToString();
        cardDescription.text = cardData.description;
        cardType.text = cardData.cardType switch
        {
            CardType.Attack => "攻击",
            CardType.Defense => "防御",
            CardType.Abilities => "技能",
            _ => throw new System.NotImplementedException()
        };
    }
}
