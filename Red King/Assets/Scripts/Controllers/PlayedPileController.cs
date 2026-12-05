using System;
using Cards;
using NUnit.Framework.Constraints;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class PlayedPileController : MonoBehaviour
{
    [SerializeField] private HandController playerHand;
    private SpriteRenderer displayCard;

    private void Awake()
    {
        displayCard = FindAnyObjectByType<SpriteRenderer>();
    }

    void OnMouseDown()
    {
        if (playerHand == null || !playerHand.currentlyPlaying) return;
        if (!playerHand.hasDrawnCard) return;

        playerHand.DiscardDrawn();
    }
}
