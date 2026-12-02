using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

namespace Cards
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class CardController : MonoBehaviour
    {
        public CardData cardData;
        private HandController handController;
        private SpriteRenderer sr;

        private void Awake()
        {
            handController = GetComponentInParent<HandController>();
            sr = GetComponent<SpriteRenderer>();
        }

        private void OnMouseDown()
        {
            if (handController == null || handController.isBot || !handController.currentlyPlaying) return;

            // Peek functionality for first turn
            if (!handController.hasPlayedFirstTurn)
            {
                if (handController.firstTurnPeekCount < 2)
                {
                    Debug.Log($"Peeking at card: {cardData.name}");
                    handController.firstTurnPeekCount++;
                    StartCoroutine(PeekAtCard(cardData));
                }
                else handController.hasPlayedFirstTurn = true;
            }

            // Play onto deck functionality
            if (!DeckController.Instance.topCard) return;
            if (DeckController.Instance.topCard.rank == cardData.rank)
            {
                PlayedCardSpawner.Instance.SpawnCard(cardData);
                Destroy(gameObject);
                handController.maxHandCapacity--;
            } 
            else
            {
                StartCoroutine(FailedPlayCard(cardData));
            }


            // Swap functionality with drawn card
            if (handController.hasDrawnCard) handController.SwapDrawnWith(cardData);
            else Debug.Log("Draw a card first");
        }

        private IEnumerator PeekAtCard(CardData card)
        {
            sr.sprite = card.cardSprite;
            yield return new WaitForSeconds(handController.peekDuration);
            sr.sprite = DeckController.Instance.cardBack;
        }

        private IEnumerator FailedPlayCard(CardData card)
        {
            // need to figure how to animate this properly, for now just log and wait
            Debug.Log($"Failed to play card: {card.name}");
            yield return new WaitForSeconds(1f);
        }
    }
}
