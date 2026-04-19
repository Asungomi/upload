using UnityEngine;
using UnityEngine.EventSystems;

public class CardDargHandle : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public GameObject arrowPrefab;
    public Transform arrowStartPoint;   // ����

    private GameObject currentArrow;
    private Card currentCard;
    private bool canMove;
    private bool canExecute;
    private CharacterBase targetCharacter;


    private void Awake()
    {
        currentCard = GetComponent<Card>();
    }

    private void OnDisable()
    {
        canMove = false;
        canExecute = false;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!currentCard.isAvailiable)
            return;
        switch (currentCard.cardData.cardType)
        {
            case CardType.Attack:

                currentArrow = Instantiate(arrowPrefab);

                // ����㴫����ͷ
                DragArrow arrow = currentArrow.GetComponent<DragArrow>();
                arrow.SetStartPoint(arrowStartPoint);

                break;

            case CardType.Defense:
            case CardType.Abilities:
                canMove = true;
                break;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!currentCard.isAvailiable)
            return;
        if (canMove)
        {
            currentCard.isAnimating = true;

            float distance = Mathf.Abs(Camera.main.transform.position.z - transform.position.z);

            Vector3 screenPos = new Vector3(Input.mousePosition.x, Input.mousePosition.y, distance);
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(screenPos);

            transform.position = worldPos;

            canExecute = worldPos.y > 1f;
        }
        else
        {
            if (eventData.pointerEnter == null) return;
            if (eventData.pointerEnter.CompareTag(tag: "Enemy"))
            {
                canExecute = true;
                targetCharacter = eventData.pointerEnter.GetComponent<CharacterBase>();
                return;
            }
            canExecute = false;
            targetCharacter = null;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!currentCard.isAvailiable)
            return;
        if (currentArrow != null)
            Destroy(currentArrow);

        if (canExecute)
        {
            currentCard.ExecuteCardEffects(currentCard.player,targetCharacter);
            
        }
        else
        {
            currentCard.RestCardTransform();
            currentCard.isAnimating = false;
        }
    }
}