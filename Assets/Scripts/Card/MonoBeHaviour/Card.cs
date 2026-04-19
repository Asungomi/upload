using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;

public class Card : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler
{
    [Header(header: "���")]
    public SpriteRenderer cardSprite;
    public TextMeshPro costText, descriptionText, typeText,cardName;
    public CardDataSO cardData;

    [Header(header: "ԭʼ����")]
    public Vector3 originalPosition;
    public Quaternion originalRotation;
    public int originalLayerOrder;

    public bool isAnimating;
    public bool isAvailiable;

    public Player player;

    [Header(header: "�㲥�¼�")]
    public ObjectEventSO discardCardEvent;
    public IntEventSO costEvent;

    private void Start()
    {
        Init(cardData);
    }

    public void Init(CardDataSO data)
    {
        cardData = data;
        if (cardSprite != null)
        {
            cardSprite.sprite = data.cardImage;
        }
        if (costText != null)
        {
            costText.text = data.cost.ToString();
        }
        if (descriptionText != null)
        {
            descriptionText.text = data.description;
        }
        if (cardName != null)
        {
            cardName.text = data.cardName;
        }
        if (typeText != null)
        {
            typeText.text = data.cardType switch
            {
                CardType.Attack => "攻击",
                CardType.Defense => "防御",
                CardType.Abilities => "技能",
                _ => "未知",
            } ;
        }
        var playerObj = GameObject.FindWithTag(tag: "Player");
        if (playerObj != null)
        {
            player = playerObj.GetComponent<Player>();
        }
    }

    public void UpdatePositionRotation(Vector3 position,Quaternion rotation)
    {
        originalPosition = position;
        originalRotation = rotation;
        originalLayerOrder = GetComponent<SortingGroup>().sortingOrder;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (isAnimating) return;
        transform.position = originalPosition + Vector3.up;
        transform.rotation = Quaternion.identity;
        GetComponent<SortingGroup>().sortingOrder = 20;

    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (isAnimating) return;
        RestCardTransform();
    }

    public void RestCardTransform()
    {
        transform.SetPositionAndRotation(originalPosition, originalRotation);
        GetComponent<SortingGroup>().sortingOrder = originalLayerOrder;
    }

    public void ExecuteCardEffects(CharacterBase from,CharacterBase target)
    {
        //���ٶ�Ӧ������֪ͨ���տ���
        costEvent.RaiseEvent(cardData.cost, this);
        discardCardEvent.RaiseEvent(this, this);
        
        // 根据卡牌名称激活对应的效果标志
        if (from is Player player)
        {
            if (cardData.cardName == "高尔基体")
            {
                player.ActivateGolgiEffect();
            }
            else if (cardData.cardName == "内质网")
            {
                player.ActivateEndoplasmicReticulumEffect();
            }
        }
        
        foreach(var effect in cardData.effects)
        {
            effect.Execute(from, target);
        }
    }

    public void UpdateCardState()
    {
        if (player != null && cardData != null && costText != null)
        {
            isAvailiable = cardData.cost <= player.CurrentMana;
            costText.color = isAvailiable ? Color.green : Color.red;
        }
    }
}
