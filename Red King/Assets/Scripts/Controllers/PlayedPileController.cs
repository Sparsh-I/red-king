using System;
using Cards;
using NUnit.Framework.Constraints;
using Unity.VisualScripting;
using UnityEngine;

public class PlayedPileController : MonoBehaviour
{
    public static PlayedPileController Instance { get; private set; }

    [SerializeField] private HandController playerHand;
    public CardData topCard = null;

    private void Awake()
    {

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;  
    }

    void OnMouseDown()
    {
        if (playerHand == null || !playerHand.currentlyPlaying) return;

        if (!playerHand.drawnCard)
        {
            if (!playerHand.hasDrawnCard)
            {
                Debug.Log("It reaches here1");
                if (transform.childCount > 0) {
                    var child = transform.GetChild(transform.childCount - 1);

                    var pileCardController = child.GetComponent<CardController>();
                    playerHand.drawnCard = pileCardController.cardData;
                    DisplayCardController.Instance.DisplayCard(pileCardController.cardData);

                    Destroy(child.gameObject);

                    if (transform.childCount > 0) topCard = transform.GetChild(transform.childCount - 1).GetComponent<CardController>().cardData;
                    else topCard = null;
                }
            }
        }
        else 
        {
            Debug.Log("It reaches here2");
            playerHand.DiscardDrawn();  
        }

    }
}
