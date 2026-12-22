
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cards;
using UnityEngine;

[System.Serializable]
public struct MemoryEntry
{
    public CardData card;
    public int position;
    public int turnsSinceSeen;

    public MemoryEntry(CardData card, int position, int turnsSinceSeen = 0)
    {
        this.card = card;
        this.position = position;
        this.turnsSinceSeen = turnsSinceSeen;
    }
}

[RequireComponent(typeof(HandController))]
public class BotBrainController : MonoBehaviour
{
    [SerializeField] private List<CardData> allCards;

    [Header("Memory")]
    [SerializeField] private List<MemoryEntry> memoryList; 
    [Tooltip("[Forget card, misremember card, forget position]")]
    [SerializeField] private List<float> memoryStrength = new(3);
    [SerializeField] private int turnCountMemoryThreshold = 4;

    [Header("Decisions")]
    [Tooltip("A drawn card with value at or below this counts as 'good'")]
    [SerializeField] private int keepThreshold = 4;
    [Tooltip("Chance to gamble a good card into an unknown slot")]
    [SerializeField, Range(0f, 1f)] private float riskSwapChance = 0.5f;

    [Header("Timing")]
    [SerializeField] private float thinkTime = 1f;

    private HandController hand;
    private AutoGridLayout agLayout;

    private void Awake()
    {
        allCards = new List<CardData>(Resources.LoadAll<CardData>("Cards"));
        hand = GetComponent<HandController>();
        agLayout = GetComponent<AutoGridLayout>();
        memoryList = new List<MemoryEntry>();;    
    }

    private static int CardValue(CardData card) => card.rank;

    private CardData FindCard(CardSuit suit, int rank) => allCards.Find(c => c.suit == suit && c.rank == rank);

    public IEnumerator PlayTurn()
    {
        AgeMemories();

        yield return new WaitForSeconds(thinkTime);
        hand.DrawCard();

        if (!hand.hasDrawnCard)
        {
            hand.EndTurn();
            yield break;
        }

        var drawn = hand.drawnCard;

        yield return new WaitForSeconds(thinkTime);

        var slot = ChooseSlotToReplace(drawn);

        if (slot >= 0)
        {
            var cards = GetHandCards();
            var target = cards[slot].cardData;

            Remember(drawn, slot);
            hand.SwapDrawnWith(target);
        } 
        else hand.DiscardDrawn(); 
    }

    public void AgeMemories()
    {
        var candidates = new HashSet<int>();
        var targetHandPosition = -1;

        foreach (var entry in memoryList)
            if (entry.turnsSinceSeen >= turnCountMemoryThreshold) candidates.Add(entry.position);

        if (candidates.Count > 0) targetHandPosition = candidates.ElementAt(Random.Range(0, candidates.Count));

        if (targetHandPosition == -1) return;

        RiskForgetting(targetHandPosition);
    }

    public int ChooseSlotToReplace(CardData drawn)
    {
        var cards = GetHandCards();
        if (cards.Count == 0) return -1;

        var drawnValue = CardValue(drawn);

        var worstSlot = -1;
        var worstValue = int.MinValue;
        var knownSlots = new HashSet<int>();

        foreach (var entry in memoryList) 
        {
            knownSlots.Add(entry.position);
            if (entry.card.rank > worstValue) 
            {
                worstValue = entry.card.rank;
                worstSlot = entry.position;
            }
        }

        if (drawnValue >= worstValue)
            for (int i = 0; i < cards.Count; i++)
                if (!knownSlots.Contains(i) && Random.value < riskSwapChance) return i;

        return worstSlot;
    }

    public void Remember(CardData card, int position)
    {
        for (int i = memoryList.Count - 1; i >= 0; i--)
            if (memoryList[i].position == position) memoryList.RemoveAt(i);

        memoryList.Add(new MemoryEntry(card, position));
    }

    public void RiskForgetting(int targetHandPosition)
    {
        // Random chance to completely forget a card
        if (Random.value < memoryStrength[0])
        {
            memoryList.RemoveAll(entry => entry.position == targetHandPosition);
            return;
        }

        // Random chance to misremember a card
        if (Random.value < memoryStrength[1])
        {
            int index = memoryList.FindIndex(e => e.position == targetHandPosition);
            if (index == -1) return;

            MemoryEntry entry = memoryList[index];
            var suits = (CardSuit[])System.Enum.GetValues(typeof(CardSuit));

            CardSuit newSuit = entry.card.suit;
            int newRank = entry.card.rank;

            switch (Random.Range(0, 6)) {
                case 0: case 1: case 2:                                 // change suit (3/6 chance)
                    newSuit = suits[Random.Range(0, suits.Length)];
                    break;
                case 3: case 4:                                         // change rank (2/6 chance)
                    newRank = Random.Range(1, 14);
                    break;
                case 5:                                                 // change both (1/6 chance)
                    newSuit = suits[Random.Range(0, suits.Length)];
                    newRank = Random.Range(1, 14);
                    break;
            }

            var misrememberedCard = FindCard(newSuit, newRank);
            if (misrememberedCard)
            {
                entry.card = misrememberedCard;
                memoryList[index] = entry;
            }

            return;
        }

        // Random chance to forget the position of a card
        if (Random.value < memoryStrength[2])
        {
            var targetEntry = memoryList.Find(entry => entry.position == targetHandPosition);       // the entry we are moving

            Debug.Log("Bot is forgetting the position of card: " + targetEntry.card.name);
            int slot = Random.Range(0, agLayout.handSize);
            if (memoryList.Exists(entry => entry.position == slot))
            {
                var newEntry = new MemoryEntry(targetEntry.card, slot, targetEntry.turnsSinceSeen);
                memoryList.RemoveAll(entry => entry.position == targetHandPosition);                // remove the old entry
                memoryList.Add(newEntry);                                                           // add the new entry with the new" position
            }
            return;
        }
    }

    public List<CardController> GetHandCards()
    {
        var list = new List<CardController>();

        foreach (Transform child in hand.transform)
        {
            var c = child.GetComponent<CardController>();
            if (c) list.Add(c);
        }
        return list;
    }
}
