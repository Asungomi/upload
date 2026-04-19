using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class CardDetailManager : MonoBehaviour
{
    public static CardDetailManager Instance;
    public List<CardDetailSO> cardDetailList;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        InitializeCardDetailList();
    }

    private void InitializeCardDetailList()
    {
        Addressables.LoadAssetsAsync<CardDetailSO>(key: "CardDetail", callback: null).Completed += OnCardDetailLoaded;
    }

    private void OnCardDetailLoaded(AsyncOperationHandle<IList<CardDetailSO>> handle)
    {
        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            cardDetailList = new List<CardDetailSO>(handle.Result);
            Debug.Log("Card detail data loaded, count: " + cardDetailList.Count);
        }
        else
        {
            Debug.LogError("No CardDetail data found!");
        }
    }

    public CardDetailSO GetCardDetail(string cardName)
    {
        if (cardDetailList == null)
        {
            Debug.LogError("Card detail list is not initialized");
            return null;
        }

        return cardDetailList.Find(detail => detail.cardName == cardName);
    }
}