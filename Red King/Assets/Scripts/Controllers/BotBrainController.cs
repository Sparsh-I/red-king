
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

public class BotBrainController : MonoBehaviour
{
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

    private void Awake()
    {
        hand = GetComponent<HandController>();
        memoryList = new List<MemoryEntry>();;    
    }

    private static int CardValue(CardData card) => card.rank;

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
        var target = -1;

        foreach (var entry in memoryList)
            if (entry.turnsSinceSeen >= turnCountMemoryThreshold) candidates.Add(entry.position);

        if (candidates.Count > 0) target = candidates.ElementAt(Random.Range(0, candidates.Count));

        if (target == -1) return;

        // Random chance to completely forget a card
        if (Random.value < memoryStrength[0])
        {
            memoryList.RemoveAll(entry => entry.position == target);
            return;
        }

        // Random chance to misremember a card
        if (Random.value < memoryStrength[1])
        {
            
        }

        // Random chance to forget the position of a card
        if (Random.value < memoryStrength[2])
        {
            
        }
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

    public void RiskForgetting()
    {
        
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
