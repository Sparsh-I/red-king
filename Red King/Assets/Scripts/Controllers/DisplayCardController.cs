using Cards;
using UnityEngine;

[RequireComponent(typeof(Renderer), typeof(SpriteRenderer))]
public class DisplayCardController : MonoBehaviour
{
    public static DisplayCardController Instance { get; private set; }

    private SpriteRenderer sr;
    [SerializeField] private float maxScale;
    [SerializeField] private float growthRate = 0.1f;
    public bool isDisplaying = false;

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


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        isDisplaying = false;
    }

    // Update is called once per frame
    void Update()
    {   
        GetComponent<Renderer>().enabled = isDisplaying;

        if (isDisplaying)
        {
            var target = Vector3.one * maxScale;
            transform.localScale = Vector3.MoveTowards(
                transform.localScale, target, growthRate * Time.deltaTime);
        }
        else transform.localScale = Vector3.one;
    }

    public void DisplayCard(CardData card)
    {
        sr.sprite = card.cardSprite;
        isDisplaying = true;
    }

    public void HideCard()
    {
        isDisplaying = false;
    }
}
