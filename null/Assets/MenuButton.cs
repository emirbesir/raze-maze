using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenuButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Image image;
    private float highlightAlpha = 0.75f;
    private float normalAlpha = 0f;

    private void Awake()
    {
        image = GetComponent<Image>();
        ChangeAlpha(normalAlpha);
    }

    private void ChangeAlpha(float alpha)
    {
        Color color = image.color;
        color.a = alpha;
        image.color = color;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        ChangeAlpha(highlightAlpha);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ChangeAlpha(normalAlpha);
    }
}
