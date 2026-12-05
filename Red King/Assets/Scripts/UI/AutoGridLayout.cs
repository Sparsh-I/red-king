using UnityEngine;

[ExecuteAlways]
public class AutoGridLayout : MonoBehaviour
{
    public int handSize = 4;
    public float cardSpacing = 1.2f;

    private void OnValidate() => ArrangeChildren();
    private void OnTransformChildrenChanged() => ArrangeChildren();

    public void ArrangeChildren()
    {
        if (transform.childCount == 0 || transform.childCount != handSize) return;

        for (int i = 0; i < handSize; i++)
        {
            int col = i % handSize;
            transform.GetChild(i).localPosition = new Vector2(col * cardSpacing - handSize / 2, 0f);
        }
    }
}
