using Cards;
using UnityEngine;

public class PlayedCardSpawner : MonoBehaviour
{
    public static PlayedCardSpawner Instance { get; private set; }

    [SerializeField] private int maxTilt;
    private int playedCardCount;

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

    void Start()
    {
        playedCardCount = 0;
    }

    public void SpawnCard(CardData card)
    {   
        playedCardCount++;

        GameObject playedCard = new("Played Card");

        playedCard.transform.position = new Vector3(0,0,0);
        playedCard.transform.SetParent(transform);

        playedCard.AddComponent<SpriteRenderer>();
        var sr = playedCard.GetComponent<SpriteRenderer>();
        sr.sprite = card.cardSprite;
        sr.sortingOrder = playedCardCount;


        playedCard.AddComponent<CardController>();
        var cc = playedCard.GetComponent<CardController>();
        cc.cardData = card;

        int randomNum = Random.Range(maxTilt * -1, maxTilt);
        playedCard.transform.rotation = Quaternion.Euler(0f, 0f, randomNum);
        PlayedPileController.Instance.topCard = card;
    }
}
