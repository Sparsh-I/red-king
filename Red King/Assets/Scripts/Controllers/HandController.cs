using System;
using System.Collections;
using Cards;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.XR;

[RequireComponent(typeof(Transform))]
public class HandController : MonoBehaviour
{
    private static AutoGridLayout agLayout;    
    private GameController gc;

    [Header("Player State")]
    public bool currentlyPlaying = false;
    public bool hasDrawnCard = false;
    public bool hasMadeFirstAction = false;
    public bool isBot = false;
    public bool readyToReveal = true;

    [Header("First Turn")]
    public bool hasPlayedFirstTurn = false;
    public int firstTurnPeekCount = 0;
    public float peekDuration = 5f;

    // [Header("Player Actions")]
    // [SerializeField] private bool canView = false;
    // [SerializeField] private bool canViewOpp = false;
    // [SerializeField] private bool canSwap = false;

    public CardData drawnCard;
    public event Action<HandController> TurnFinished;

    private void Awake()
    {
        agLayout = FindAnyObjectByType<AutoGridLayout>();
        gc = FindAnyObjectByType<GameController>();
        hasPlayedFirstTurn = false;
        readyToReveal = false;
    }

    public void DealStartingHand() => DeckController.Instance.DealToHand(transform, agLayout.handSize);

    public void BeginTurn()
    {
        if (readyToReveal) RevealHand();

        currentlyPlaying = true;
        hasMadeFirstAction = false;
        hasDrawnCard = false;
        drawnCard = null;
        HighlightHand(true);

        if (isBot)
        {
            var brain = GetComponent<BotBrainController>();
            StartCoroutine(brain != null ? brain.PlayTurn() : BotTurn());   // old BotTurn as fallback
        }
    }

    public void EndTurn()
    {
        if (!hasMadeFirstAction)
        {
            Debug.LogWarning("You can't end turn without drawing a card");
            return;
        }
        currentlyPlaying = false;
        HighlightHand(false);
    }

    public void FinishTurn()
    {
        if (!hasMadeFirstAction)
        {
            Debug.LogWarning("You can't finish turn without drawing a card");
            return;
        }
        hasDrawnCard = false;
        drawnCard = null;
        TurnFinished?.Invoke(this);
    }

    public void ReadyToRevealHand()
    {
        readyToReveal = true;
        gc.isLastTurn = readyToReveal;
        EndTurn();
        FinishTurn();
    }

    public void RevealHand()
    {
        foreach (Transform child in transform)
        {
            var card = child.GetComponent<CardController>();
            card.RevealCard();
        }
    }

    public void DrawCard()
    {
        if (!currentlyPlaying || hasDrawnCard) return;

        drawnCard = DeckController.Instance.DrawTop();
        if (drawnCard == null) return;

        hasPlayedFirstTurn = true;
        hasDrawnCard = true;
        hasMadeFirstAction = true;
        if (!isBot) DisplayCardController.Instance.DisplayCard(drawnCard);
    }

    public void SwapDrawnWith(CardData cardInHand)
    {
        if (!currentlyPlaying || !drawnCard) return;

        hasDrawnCard = true;
        hasMadeFirstAction = true;

        PlayedCardSpawner.Instance.SpawnCard(cardInHand);
        ReplaceCard(cardInHand, drawnCard);

        DisplayCardController.Instance.HideCard();

        if (gc.isLastTurn) RevealHand();

        if (isBot) FinishTurn();
        drawnCard = null;
    }

    public void DiscardDrawn()
    {
        if (!currentlyPlaying || !drawnCard) return;

        PlayedCardSpawner.Instance.SpawnCard(drawnCard);
        DisplayCardController.Instance.HideCard();
        drawnCard = null;

        if (isBot) FinishTurn();
    }

    private IEnumerator BotTurn() // deprecated
    {
        yield return new WaitForSeconds(1f);
        DrawCard();
        if (!hasDrawnCard) { FinishTurn(); yield break; }

        yield return new WaitForSeconds(1f);
        var cards = GetComponentsInChildren<CardController>();
        if (cards.Length > 0 && UnityEngine.Random.value > 0.5f)
            SwapDrawnWith(cards[UnityEngine.Random.Range(0, cards.Length)].cardData);
        else
            DiscardDrawn();
    }

    public void ReplaceCard(CardData cardInHand, CardData newCard)
    {
        foreach (Transform child in transform)
        {
            var controller = child.GetComponent<CardController>();
            if (controller == null || controller.cardData != cardInHand) continue;

            controller.cardData = newCard;
            child.name = newCard.name;

            if (DeckController.Instance.debugMode) child.GetComponent<CardView>().Setup(newCard, newCard.cardSprite);
            else  child.GetComponent<CardView>().Setup(newCard, DeckController.Instance.cardBack);

            return;
        }
    }

    public void HighlightHand(bool on)
    {
        foreach (var outline in GetComponentsInChildren<CardOutline>())
            outline.SetOutline(on);
    }
}
